using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;

namespace SaludTotal.Application.Interfaces.Services;

public interface IExpedienteService
{
    Task<ExpedienteResponse> GetByPacienteIdAsync(int pacienteId, CancellationToken ct = default);
    Task<(ExpedienteResponse Expediente, bool Creado)> UpsertAsync(int pacienteId, UpsertExpedienteRequest request, CancellationToken ct = default);
}
