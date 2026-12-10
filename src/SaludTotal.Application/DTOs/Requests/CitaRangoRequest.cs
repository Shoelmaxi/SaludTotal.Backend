using SaludTotal.Application.DTOs.Common;

namespace SaludTotal.Application.DTOs.Requests;

public class CitaRangoRequest : PaginacionRequest
{
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
}
