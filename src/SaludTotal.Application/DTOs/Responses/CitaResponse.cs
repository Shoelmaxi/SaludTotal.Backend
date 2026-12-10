namespace SaludTotal.Application.DTOs.Responses;

public class CitaResponse
{
    public int Id { get; set; }
    public int MedicoId { get; set; }
    public string MedicoNombre { get; set; } = string.Empty;
    public int PacienteId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;
    public DateTime FechaCita { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
}
