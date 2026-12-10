using System;
using SaludTotal.Application.DTOs.Common;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;

namespace SaludTotal.Application.Interfaces.Services;

public interface IPacienteService
{
    Task<PagedResult<PacienteResponse>> GetPagedAsync(PacienteFiltroRequest filtro);
    Task<PacienteResponse> GetByIdAsync(int id);
    Task<PacienteResponse> CreateAsync(CreatePacienteRequest request);
    Task UpdateAsync(int id, UpdatePacienteRequest request);
    Task DeleteAsync(int id);
}
