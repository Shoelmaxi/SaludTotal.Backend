using FluentValidation;
using Mapster;
using Microsoft.Extensions.Caching.Memory;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;
using SaludTotal.Application.Exceptions;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Application.Interfaces.Services;
using SaludTotal.Domain.Entities;
using SaludTotal.Application.Common;

namespace SaludTotal.Application.Services;

public class EspecialidadService : IEspecialidadService
{
    private readonly IRepository<Especialidad> _repo;
    private readonly IMedicoRepository _repoMedico;
    private readonly IValidator<CreateEspecialidadRequest> _createValidator;
    private readonly IValidator<UpdateEspecialidadRequest> _updateValidator;
    private const string CacheKey = CacheKeys.Especialidades;
    private readonly IMemoryCache _cache;

    public EspecialidadService(IRepository<Especialidad> repository, IMedicoRepository medicoRepository, IValidator<CreateEspecialidadRequest> createValidator, IValidator<UpdateEspecialidadRequest> updateValidator, IMemoryCache cache)
    {
        _repo = repository;
        _repoMedico = medicoRepository;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _cache = cache;
    }
    public async Task<EspecialidadResponse> CreateAsync(CreateEspecialidadRequest request, CancellationToken ct = default)
    {
        await _createValidator.ValidateAndThrowAsync(request, ct);
        var nombre = request.Nombre.Trim();
        var exists = await _repo.ExistsAsync(e => e.Nombre == nombre, ct);
        if (exists)
        {
            throw new ConflictoException("ESPECIALIDAD_EXISTENTE", $"La especialidad con el nombre {nombre} ya existe");
        }
        
        var especialidad = request.Adapt<Especialidad>();
        especialidad.Nombre = nombre;
        especialidad.Descripcion = request.Descripcion?.Trim();
        _repo.Add(especialidad);
        await _repo.SaveChangesAsync(ct);
        _cache.Remove(CacheKey);
        return especialidad.Adapt<EspecialidadResponse>();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var especialidad = await _repo.GetByIdAsync(id, ct);
        if (especialidad == null)
        {
            throw new RecursoNoEncontradoException("ESPECIALIDAD_NO_ENCONTRADA",$"La especialidad con id {id} no existe" );
        }
        var existsMedico = await _repoMedico.ExistsAsync(m => m.EspecialidadId == id, ct);
        if (existsMedico)
        {
            throw new ConflictoException("MEDICO_ASOCIADO", $"La especialidad con el id {id} tiene medicos asociados a ella");
        }
        _repo.Remove(especialidad);
        await _repo.SaveChangesAsync(ct);
        _cache.Remove(CacheKey);
    }

    public async Task<ICollection<EspecialidadResponse>> GetAllAsync(CancellationToken ct = default)
    {
        if (_cache.TryGetValue(CacheKey, out ICollection<EspecialidadResponse>? cached))
        {
            return cached!;
        }

        var especialidades = (await _repo.GetAllAsync(ct)).Adapt<List<EspecialidadResponse>>();
        _cache.Set(CacheKey, especialidades, CacheKeys.Duration);

        return especialidades;
    }

    public async Task<EspecialidadDetalleResponse> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var especialidad = await _repo.GetByIdAsync(id, ct);
        if (especialidad == null)
        {
            throw new RecursoNoEncontradoException("ESPECIALIDAD_NO_ENCONTRADA",$"La especialidad con id {id} no existe" );
        }
        var detalle = especialidad.Adapt<EspecialidadDetalleResponse>();
        var medicos = await _repoMedico.GetByEspecialidadAsync(id, ct);
        detalle.Medicos = medicos.Adapt<List<MedicoResumenResponse>>();
        return detalle;
    }

    public async Task UpdateAsync(int id, UpdateEspecialidadRequest request, CancellationToken ct = default)
    {
        await _updateValidator.ValidateAndThrowAsync(request, ct);
        var especialidad = await _repo.GetByIdAsync(id, ct);
        if (especialidad == null)
        {
            throw new RecursoNoEncontradoException("ESPECIALIDAD_NO_ENCONTRADA",$"La especialidad con id {id} no existe" );
        }
        var nombre = request.Nombre.Trim();
        var exists = await _repo.ExistsAsync(e => e.Nombre == nombre && e.Id != id, ct);
        if (exists)
        {
            throw new ConflictoException("ESPECIALIDAD_EXISTENTE", $"La especialidad con el nombre {nombre} ya existe");
        }
        request.Adapt(especialidad);
        especialidad.Nombre = nombre;
        especialidad.Descripcion = request.Descripcion?.Trim();
        await _repo.SaveChangesAsync(ct);
        _cache.Remove(CacheKey);
    }
}
