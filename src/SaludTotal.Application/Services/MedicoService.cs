using System;
using FluentValidation;
using FluentValidation.Results;
using Mapster;
using SaludTotal.Application.Common;
using SaludTotal.Application.DTOs.Common;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;
using SaludTotal.Application.Exceptions;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Application.Interfaces.Security;
using SaludTotal.Application.Interfaces.Services;
using SaludTotal.Domain.Constants;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Application.Services;

public class MedicoService : IMedicoService
{
    private readonly IMedicoRepository _repo;
    private readonly IValidator<MedicoFiltroRequest> _filtroValidator;
    private readonly IValidator<CreateMedicoRequest> _createValidator;
    private readonly IRepository<Especialidad> _repoEspecialidad;
    private readonly IValidator<UpdateMedicoRequest> _updateValidator;
    private readonly IRepository<Cita> _repoCita;
    private readonly IUsuarioRepository _repoUsuario;
    private readonly IPasswordHasher _hasher;
    private readonly IFileStorage _storage;
    private readonly IUsuarioActual _usuarioActual;

    public MedicoService(
        IMedicoRepository repo, 
        IValidator<MedicoFiltroRequest> filtroValidator, 
        IValidator<CreateMedicoRequest> createValidator, 
        IRepository<Especialidad> repoEspecialidad, 
        IValidator<UpdateMedicoRequest> updateValidator,
        IRepository<Cita> repoCita,
        IUsuarioRepository usuarioRepository,
        IPasswordHasher passwordHasher,
        IFileStorage storage,
        IUsuarioActual usuarioActual)
    {
        _filtroValidator = filtroValidator;
        _repo = repo;
        _createValidator = createValidator;
        _repoEspecialidad = repoEspecialidad;
        _updateValidator = updateValidator;
        _repoCita = repoCita;
        _repoUsuario = usuarioRepository;
        _hasher = passwordHasher;
        _storage = storage;
        _usuarioActual = usuarioActual;
    }

    public async Task<PagedResult<MedicoResponse>> GetPagedAsync(MedicoFiltroRequest filtro)
{
    await _filtroValidator.ValidateAndThrowAsync(filtro);
    var (items, total) = await _repo.GetPagedAsync(filtro.EspecialidadId, filtro.Nombre?.Trim(), filtro.Pagina, filtro.TamanoPagina);
    return new PagedResult<MedicoResponse>
    {
        Items = items.Adapt<List<MedicoResponse>>(),
        Pagina = filtro.Pagina,
        Tamano = filtro.TamanoPagina,
        Total = total
    };
}

public async Task<MedicoResponse> GetByIdAsync(int id)
{
    ValidarAccesoAlMedico(id);
    var medico = await _repo.GetByIdConEspecialidadAsync(id)
        ?? throw new RecursoNoEncontradoException("MEDICO_NO_ENCONTRADO", $"El médico con id {id} no existe");
    return medico.Adapt<MedicoResponse>();
}

public async Task<MedicoResponse> CreateAsync(CreateMedicoRequest request)
{
    await _createValidator.ValidateAndThrowAsync(request);                        

    var especialidad = await _repoEspecialidad.GetByIdAsync(request.EspecialidadId)
        ?? throw new RecursoNoEncontradoException("ESPECIALIDAD_NO_ENCONTRADA", $"La especialidad con id {request.EspecialidadId} no existe");

    var email = request.Email.Trim().ToLower();
    if (await _repo.ExistsAsync(m => m.Email == email))
        throw new ConflictoException("MEDICO_EMAIL_EXISTENTE", $"Ya existe un médico con el email {email}");
    
    if (await _repoUsuario.ExistsAsync(u => u.NombreUsuario == email))
        throw new ConflictoException("USUARIO_EXISTENTE", $"Ya existe una cuenta con el usuario {email}");

    var medico = request.Adapt<Medico>();
    medico.NombreCompleto = request.NombreCompleto.Trim();
    medico.Email = email;
    medico.Telefono = request.Telefono?.Trim();
    medico.Especialidad = especialidad;     

    var usuario = new Usuario
    {
        Medico = medico,
        NombreUsuario = email,
        PasswordHash = _hasher.Hash(request.Password),
        Rol = Roles.Medico
    };

    _repo.Add(medico);
    _repoUsuario.Add(usuario);
    await _repo.SaveChangesAsync();
    return medico.Adapt<MedicoResponse>();
}

public async Task UpdateAsync(int id, UpdateMedicoRequest request)
{
    await _updateValidator.ValidateAndThrowAsync(request);
    var medico = await _repo.GetByIdAsync(id)
        ?? throw new RecursoNoEncontradoException("MEDICO_NO_ENCONTRADO", $"El médico con id {id} no existe");

    if (!await _repoEspecialidad.ExistsAsync(e => e.Id == request.EspecialidadId))
        throw new RecursoNoEncontradoException("ESPECIALIDAD_NO_ENCONTRADA", $"La especialidad con id {request.EspecialidadId} no existe");

    var email = request.Email.Trim().ToLower();
    if (await _repo.ExistsAsync(m => m.Email == email && m.Id != id))
        throw new ConflictoException("MEDICO_EMAIL_EXISTENTE", $"Ya existe un médico con el email {email}");

    var usuario = await _repoUsuario.GetByMedicoIdAsync(id);
    if (usuario != null && await _repoUsuario.ExistsAsync(u => u.NombreUsuario == email && u.Id != usuario.Id))
        throw new ConflictoException("USUARIO_EXISTENTE", $"Ya existe una cuenta con el usuario {email}");

    request.Adapt(medico);
    medico.NombreCompleto = request.NombreCompleto.Trim();
    medico.Email = email;
    medico.Telefono = request.Telefono?.Trim();
    
    if (usuario != null) usuario.NombreUsuario = email;

    await _repo.SaveChangesAsync();
}

public async Task DeleteAsync(int id)
{
    var medico = await _repo.GetByIdAsync(id)
        ?? throw new RecursoNoEncontradoException("MEDICO_NO_ENCONTRADO", $"El médico con id {id} no existe");

    if (await _repoCita.ExistsAsync(c => c.MedicoId == id))
        throw new ConflictoException("MEDICO_CON_CITAS", $"El médico con id {id} tiene citas asociadas");

    var usuario = await _repoUsuario.GetByMedicoIdAsync(id);
    if (usuario != null) _repoUsuario.Remove(usuario);

    _repo.Remove(medico);
    await _repo.SaveChangesAsync();
    if (medico.FotoUrl != null) _storage.Delete(medico.FotoUrl);

}
public async Task SubirFotoAsync(int id, Stream contenido, long tamano)
{
    if (tamano == 0 || tamano > ArchivosPermitidos.TamanoMaximoFoto)
        throw new ValidationException([new ValidationFailure("Foto", "La foto es obligatoria y no puede superar 2 MB.")]);

    var extension = ArchivosPermitidos.DetectarExtensionImagen(contenido)
        ?? throw new ValidationException([new ValidationFailure("Foto", "La foto debe ser JPEG o PNG.")]);

    var medico = await _repo.GetByIdAsync(id)
        ?? throw new RecursoNoEncontradoException("MEDICO_NO_ENCONTRADO", $"El médico con id {id} no existe");

    var anterior = medico.FotoUrl;
    medico.FotoUrl = await _storage.SaveAsync(contenido, "medicos", extension);
    await _repo.SaveChangesAsync();

    if (anterior != null) _storage.Delete(anterior);
}

public async Task<(Stream Contenido, string ContentType)> GetFotoAsync(int id)
{
    ValidarAccesoAlMedico(id);
    var medico = await _repo.GetByIdAsync(id)
        ?? throw new RecursoNoEncontradoException("MEDICO_NO_ENCONTRADO", $"El médico con id {id} no existe");

    var stream = (medico.FotoUrl == null ? null : _storage.OpenRead(medico.FotoUrl))
        ?? throw new RecursoNoEncontradoException("FOTO_NO_ENCONTRADA", $"El médico con id {id} no tiene foto");

    var contentType = medico.FotoUrl!.EndsWith(".png") ? "image/png" : "image/jpeg";
    return (stream, contentType);
}

private void ValidarAccesoAlMedico(int id)
{
    if (!_usuarioActual.EsAdmin && _usuarioActual.MedicoId != id)
        throw new AccesoDenegadoException("ACCESO_DENEGADO", "Solo puedes ver tu propio perfil de médico");
}
}