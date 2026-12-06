
namespace SaludTotal.Domain.Entities;

public class Paciente
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public DateOnly FechaNacimiento { get; set; }
}
