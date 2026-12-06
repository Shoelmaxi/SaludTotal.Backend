
using SaludTotal.Domain.Constants;

namespace SaludTotal.Domain.Entities;

public class Cita
{
    public int Id { get; set; }
    public int MedicoId { get; set; }
    public Medico Medico { get; set; } = null!;
    public int PacienteId { get; set; }
    public Paciente Paciente { get; set; } = null!;
    public DateTime FechaRegistro { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string Estado { get; set; } = EstadosCita.Programada;
    public DateTime FechaCita { get; set; }
}
