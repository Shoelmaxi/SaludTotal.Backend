using System;
using FluentValidation;
using Mapster;
using SaludTotal.Application.DTOs.Common;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;
using SaludTotal.Application.Exceptions;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Application.Interfaces.Services;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Application.Services;

public class PacienteService: IPacienteService
{
    private readonly IPacienteRepository _repo;
    private readonly IRepository<Cita> _repoCita;
    private readonly IRepository<Expediente> _repoExpediente;
    private readonly IValidator<UpdatePacienteRequest> _updateValidator;
    private readonly IValidator<PacienteFiltroRequest> _filtroValidator;
    private readonly IValidator<CreatePacienteRequest> _createValidator;

    public PacienteService(
        IPacienteRepository repo,
        IRepository<Cita> repoCita,
        IRepository<Expediente> repoExpediente,
        IValidator<CreatePacienteRequest> createValidator,
        IValidator<UpdatePacienteRequest> updateValidator,
        IValidator<PacienteFiltroRequest> filtroValidator)
    {
        _repo = repo;
        _repoCita = repoCita;
        _repoExpediente = repoExpediente;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _filtroValidator = filtroValidator;
    }

    public async Task<PacienteResponse> CreateAsync(CreatePacienteRequest request, CancellationToken ct = default)
    {
        await _createValidator.ValidateAndThrowAsync(request, ct);

        var email = request.Email.Trim().ToLower();
        if (await _repo.ExistsAsync(m => m.Email == email, ct))
            throw new ConflictoException("PACIENTE_EMAIL_EXISTENTE", $"Ya existe un paciente con el email {email}");                        

        var paciente = request.Adapt<Paciente>();
        paciente.NombreCompleto = request.NombreCompleto.Trim();
        paciente.Email = email;
        paciente.Telefono = request.Telefono?.Trim();     

        _repo.Add(paciente);
        await _repo.SaveChangesAsync(ct);
        return paciente.Adapt<PacienteResponse>();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var paciente = await _repo.GetByIdAsync(id, ct)
            ?? throw new RecursoNoEncontradoException("PACIENTE_NO_ENCONTRADO", $"El paciente con id {id} no existe");

        if (await _repoCita.ExistsAsync(c => c.PacienteId == id, ct))
        throw new ConflictoException("PACIENTE_CON_CITAS", $"El paciente con id {id} tiene citas asociadas");

        if (await _repoExpediente.ExistsAsync(e => e.PacienteId == id, ct))
        throw new ConflictoException("PACIENTE_CON_EXPEDIENTE", $"El paciente con id {id} tiene un expediente asociado");

        _repo.Remove(paciente);
        await _repo.SaveChangesAsync(ct);
    }

    public async Task<PacienteResponse> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var paciente = await _repo.GetByIdAsync(id, ct)
            ?? throw new RecursoNoEncontradoException("PACIENTE_NO_ENCONTRADO", $"El paciente con id {id} no existe");
        return paciente.Adapt<PacienteResponse>();
    }

    public async Task<PagedResult<PacienteResponse>> GetPagedAsync(PacienteFiltroRequest filtro, CancellationToken ct = default)
    {
        await _filtroValidator.ValidateAndThrowAsync(filtro, ct);
        var (items, total) = await _repo.GetPagedAsync(filtro.Busqueda, filtro.Pagina, filtro.TamanoPagina, ct);
        return new PagedResult<PacienteResponse>
        {
            Items = items.Adapt<List<PacienteResponse>>(),
            Pagina = filtro.Pagina,
            Tamano = filtro.TamanoPagina,
            Total = total
        };
    }

    public async Task UpdateAsync(int id, UpdatePacienteRequest request, CancellationToken ct = default)
{
    await _updateValidator.ValidateAndThrowAsync(request, ct);
    var paciente = await _repo.GetByIdAsync(id, ct)
        ?? throw new RecursoNoEncontradoException("PACIENTE_NO_ENCONTRADO", $"El paciente con id {id} no existe");


    var email = request.Email.Trim().ToLower();
    if (await _repo.ExistsAsync(p => p.Email == email && p.Id != id, ct))
        throw new ConflictoException("PACIENTE_EMAIL_EXISTENTE", $"Ya existe un paciente con el email {email}");  

    request.Adapt(paciente);
    paciente.NombreCompleto = request.NombreCompleto.Trim();
    paciente.Email = email;
    paciente.Telefono = request.Telefono?.Trim();

    await _repo.SaveChangesAsync(ct);
}
}
