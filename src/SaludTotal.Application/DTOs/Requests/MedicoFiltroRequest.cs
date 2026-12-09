using SaludTotal.Application.DTOs.Common;

namespace SaludTotal.Application.DTOs.Requests;

public class MedicoFiltroRequest : PaginacionRequest
{
    public int? EspecialidadId { get; set; }
    public string? Nombre { get; set; }
}