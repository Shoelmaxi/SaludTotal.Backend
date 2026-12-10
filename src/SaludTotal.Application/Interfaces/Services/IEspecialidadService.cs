using System;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;

namespace SaludTotal.Application.Interfaces.Services;

public interface IEspecialidadService
{
    Task<ICollection<EspecialidadResponse>> GetAllAsync(CancellationToken ct = default);
    Task<EspecialidadDetalleResponse> GetByIdAsync(int id, CancellationToken ct = default);
    Task<EspecialidadResponse> CreateAsync(CreateEspecialidadRequest request, CancellationToken ct = default);
    Task UpdateAsync(int id, UpdateEspecialidadRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);

}
