namespace SaludTotal.Application.DTOs.Requests;

public class UpsertExpedienteRequest
{
    public string? Alergias { get; set; }
    public string? MedicamentosActuales { get; set; }
    public string? Notas { get; set; }
}
