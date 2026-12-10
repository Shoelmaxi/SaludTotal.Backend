using SaludTotal.Application.DTOs.Common;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;

namespace SaludTotal.Application.Interfaces.Services;

public interface ICitaService
{
    Task<PagedResult<CitaResponse>> GetPagedAsync(CitaFiltroRequest filtro);
    Task<CitaResponse> GetByIdAsync(int id);
    Task<PagedResult<CitaResponse>> GetByMedicoAsync(int medicoId, CitaRangoRequest rango);
    Task<CitaResponse> CreateAsync(CreateCitaRequest request);
    Task ReprogramarAsync(int id, ReprogramarCitaRequest request);
    Task CambiarEstadoAsync(int id, CambiarEstadoCitaRequest request);
}
