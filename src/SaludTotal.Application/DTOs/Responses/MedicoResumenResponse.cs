using System;

namespace SaludTotal.Application.DTOs.Responses;

public class MedicoResumenResponse
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
}
