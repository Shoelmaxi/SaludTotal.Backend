public class CreateMedicoRequest
{
    public string NombreCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public int EspecialidadId { get; set; }
    public string Password { get; set; } = string.Empty;
}