using System;
using System.Net.NetworkInformation;
using FluentValidation;
using Mapster;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;
using SaludTotal.Application.Exceptions;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Application.Interfaces.Services;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Application.Services;

public class EspecialidadService : IEspecialidadService
{
    private readonly IRepository<Especialidad> _repo;
    private readonly IMedicoRepository _repoMedico;
    private readonly IValidator<CreateEspecialidadRequest> _createValidator;
    private readonly IValidator<UpdateEspecialidadRequest> _updateValidator;

    public EspecialidadService(IRepository<Especialidad> repository, IMedicoRepository medicoRepository, IValidator<CreateEspecialidadRequest> createValidator, IValidator<UpdateEspecialidadRequest> updateValidator)
    {
        _repo = repository;
        _repoMedico = medicoRepository;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }
    public async Task<EspecialidadResponse> CreateAsync(CreateEspecialidadRequest request)
    {
        await _createValidator.ValidateAndThrowAsync(request);
        var nombre = request.Nombre.Trim();
        var exists = await _repo.ExistsAsync(e => e.Nombre == nombre);
        if (exists)
        {
            throw new ConflictoException("ESPECIALIDAD_EXISTENTE", $"La especialidad con el nombre {nombre} ya existe");
        }
        
        var especialidad = request.Adapt<Especialidad>();
        especialidad.Nombre = nombre;
        especialidad.Descripcion = request.Descripcion?.Trim();
        _repo.Add(especialidad);
        await _repo.SaveChangesAsync();
        return especialidad.Adapt<EspecialidadResponse>();
    }

    public async Task DeleteAsync(int id)
    {
        var especialidad = await _repo.GetByIdAsync(id);
        if (especialidad == null)
        {
            throw new RecursoNoEncontradoException("ESPECIALIDAD_NO_ENCONTRADA",$"La especialidad con id {id} no existe" );
        }
        var existsMedico = await _repoMedico.ExistsAsync(m => m.EspecialidadId == id);
        if (existsMedico)
        {
            throw new ConflictoException("MEDICO_ASOCIADO", $"La especialidad con el id {id} tiene medicos asociados a ella");
        }
        _repo.Remove(especialidad);
        await _repo.SaveChangesAsync();
    }

    public async Task<ICollection<EspecialidadResponse>> GetAllAsync()
    {
        var especialidades = await _repo.GetAllAsync();

        return especialidades.Adapt<List<EspecialidadResponse>>();
    }

    public async Task<EspecialidadDetalleResponse> GetByIdAsync(int id)
    {
        var especialidad = await _repo.GetByIdAsync(id);
        if (especialidad == null)
        {
            throw new RecursoNoEncontradoException("ESPECIALIDAD_NO_ENCONTRADA",$"La especialidad con id {id} no existe" );
        }
        var detalle = especialidad.Adapt<EspecialidadDetalleResponse>();
        var medicos = await _repoMedico.GetByEspecialidadAsync(id);
        detalle.Medicos = medicos.Adapt<List<MedicoResumenResponse>>();
        return detalle;
    }

    public async Task UpdateAsync(int id, UpdateEspecialidadRequest request)
    {
        await _updateValidator.ValidateAndThrowAsync(request);
        var especialidad = await _repo.GetByIdAsync(id);
        if (especialidad == null)
        {
            throw new RecursoNoEncontradoException("ESPECIALIDAD_NO_ENCONTRADA",$"La especialidad con id {id} no existe" );
        }
        var nombre = request.Nombre.Trim();
        var exists = await _repo.ExistsAsync(e => e.Nombre == nombre && e.Id != id);
        if (exists)
        {
            throw new ConflictoException("ESPECIALIDAD_EXISTENTE", $"La especialidad con el nombre {nombre} ya existe");
        }
        request.Adapt(especialidad);
        especialidad.Nombre = nombre;
        especialidad.Descripcion = request.Descripcion?.Trim();
        await _repo.SaveChangesAsync();
    }
}
