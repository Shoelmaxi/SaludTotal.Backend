using System;

namespace SaludTotal.Application.DTOs.Requests;

public class CreatePacienteRequest
{
    public string NombreCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public DateOnly FechaNacimiento { get; set; }
}
