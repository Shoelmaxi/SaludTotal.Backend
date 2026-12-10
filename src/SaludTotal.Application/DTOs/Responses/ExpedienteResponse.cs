namespace SaludTotal.Application.DTOs.Responses;

public class ExpedienteResponse
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public string? Alergias { get; set; }
    public string? MedicamentosActuales { get; set; }
    public string? Notas { get; set; }
}
