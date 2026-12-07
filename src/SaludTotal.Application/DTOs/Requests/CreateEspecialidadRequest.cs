using System;

namespace SaludTotal.Application.DTOs.Requests;

public class CreateEspecialidadRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
}
