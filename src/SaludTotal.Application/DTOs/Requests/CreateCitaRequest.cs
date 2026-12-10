namespace SaludTotal.Application.DTOs.Requests;

public class CreateCitaRequest
{
    public int MedicoId { get; set; }
    public int PacienteId { get; set; }
    public DateTime FechaCita { get; set; }
    public string Motivo { get; set; } = string.Empty;
}
