namespace SaludTotal.Application.DTOs.Requests;

public class ReprogramarCitaRequest
{
    public DateTime FechaCita { get; set; }
    public string Motivo { get; set; } = string.Empty;
}
