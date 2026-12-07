using System;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Application.DTOs.Responses;

public class EspecialidadDetalleResponse
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public List<MedicoResumenResponse> Medicos { get; set; } = new();
}
