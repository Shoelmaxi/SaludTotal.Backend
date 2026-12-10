using SaludTotal.Application.DTOs.Common;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;

namespace SaludTotal.Application.Interfaces.Services;

public interface ICitaService
{
    Task<PagedResult<CitaResponse>> GetPagedAsync(CitaFiltroRequest filtro, CancellationToken ct = default);
    Task<CitaResponse> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PagedResult<CitaResponse>> GetByMedicoAsync(int medicoId, CitaRangoRequest rango, CancellationToken ct = default);
    Task<CitaResponse> CreateAsync(CreateCitaRequest request, CancellationToken ct = default);
    Task ReprogramarAsync(int id, ReprogramarCitaRequest request, CancellationToken ct = default);
    Task CambiarEstadoAsync(int id, CambiarEstadoCitaRequest request, CancellationToken ct = default);
}
