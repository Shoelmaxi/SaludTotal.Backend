using System;
using SaludTotal.Application.DTOs.Common;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;

namespace SaludTotal.Application.Interfaces.Services;

public interface IMedicoService
{
    Task<PagedResult<MedicoResponse>> GetPagedAsync(MedicoFiltroRequest filtro, CancellationToken ct = default);
    Task<MedicoResponse> GetByIdAsync(int id, CancellationToken ct = default);
    Task<MedicoResponse> CreateAsync(CreateMedicoRequest request, CancellationToken ct = default);
    Task UpdateAsync(int id, UpdateMedicoRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task SubirFotoAsync(int id, Stream contenido, long tamano, CancellationToken ct = default);
    Task<(Stream Contenido, string ContentType)> GetFotoAsync(int id, CancellationToken ct = default);
}
