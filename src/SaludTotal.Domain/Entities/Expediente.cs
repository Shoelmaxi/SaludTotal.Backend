
namespace SaludTotal.Domain.Entities;

public class Expediente
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public Paciente Paciente { get; set; } = null!;
    public string? Alergias { get; set; }
    public string? MedicamentosActuales { get; set; }
    public string? Notas { get; set; }
}
