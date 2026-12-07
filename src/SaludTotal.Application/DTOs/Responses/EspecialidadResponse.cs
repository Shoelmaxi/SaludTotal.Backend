using System;

namespace SaludTotal.Application.DTOs.Responses;

public class EspecialidadResponse
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
}
