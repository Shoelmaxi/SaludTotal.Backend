using System;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;

namespace SaludTotal.Application.Interfaces.Services;

public interface IEspecialidadService
{
    Task<ICollection<EspecialidadResponse>> GetAllAsync();
    Task<EspecialidadDetalleResponse> GetByIdAsync(int id);
    Task<EspecialidadResponse> CreateAsync(CreateEspecialidadRequest request);
    Task UpdateAsync(int id, UpdateEspecialidadRequest request);
    Task DeleteAsync(int id);

}
