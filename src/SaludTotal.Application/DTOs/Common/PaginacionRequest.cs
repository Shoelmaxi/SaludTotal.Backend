using SaludTotal.Application.Common;

namespace SaludTotal.Application.DTOs.Common;

public abstract class PaginacionRequest
{
    public int Pagina { get; set; } = Paginacion.PaginaPorDefecto;
    public int TamanoPagina { get; set; } = Paginacion.TamanoPorDefecto;   // ?tamanoPagina= como pide el PDF
}