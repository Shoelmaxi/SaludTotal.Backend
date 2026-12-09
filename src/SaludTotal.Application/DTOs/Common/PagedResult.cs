namespace SaludTotal.Application.DTOs.Common;

public class PagedResult<T>
{
    public required IReadOnlyList<T> Items { get; set; }
    public int Pagina { get; set; }
    public int Tamano { get; set; }
    public int Total { get; set; }

    public int TotalPaginas => (int)Math.Ceiling((double)Total / Tamano);
    public bool TieneAnterior => Pagina > 1;
    public bool TieneSiguiente => Pagina < TotalPaginas;
}
