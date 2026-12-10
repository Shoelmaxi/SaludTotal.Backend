using SaludTotal.Application.DTOs.Common;

namespace SaludTotal.Application.DTOs.Requests;

public class CitaFiltroRequest : PaginacionRequest
{
    public int? MedicoId { get; set; }
    public int? PacienteId { get; set; }
    public string? Estado { get; set; }
}
