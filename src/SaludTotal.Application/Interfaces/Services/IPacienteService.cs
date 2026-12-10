using System;
using SaludTotal.Application.DTOs.Common;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;

namespace SaludTotal.Application.Interfaces.Services;

public interface IPacienteService
{
    Task<PagedResult<PacienteResponse>> GetPagedAsync(PacienteFiltroRequest filtro, CancellationToken ct = default);
    Task<PacienteResponse> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PacienteResponse> CreateAsync(CreatePacienteRequest request, CancellationToken ct = default);
    Task UpdateAsync(int id, UpdatePacienteRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
