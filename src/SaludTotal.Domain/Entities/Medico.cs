
namespace SaludTotal.Domain.Entities;

public class Medico
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public Especialidad Especialidad { get; set; } = null!;
    public int EspecialidadId { get; set; }
    public string? FotoUrl { get; set; }
}
