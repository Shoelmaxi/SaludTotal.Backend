using System;
using SaludTotal.Application.DTOs.Common;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;

namespace SaludTotal.Application.Interfaces.Services;

public interface IMedicoService
{
    Task<PagedResult<MedicoResponse>> GetPagedAsync(MedicoFiltroRequest filtro);
    Task<MedicoResponse> GetByIdAsync(int id);
    Task<MedicoResponse> CreateAsync(CreateMedicoRequest request);
    Task UpdateAsync(int id, UpdateMedicoRequest request);
    Task DeleteAsync(int id);
}
