
namespace SaludTotal.Domain.Constants;

public static class EstadosCita
{
    public const string Programada = "Programada";
    public const string Confirmada = "Confirmada";
    public const string Cancelada = "Cancelada";
    public const string Completada = "Completada";

    public static readonly string[] Todos = [Programada, Confirmada, Cancelada, Completada];

    private static readonly Dictionary<string, string[]> Transiciones = new()
    {
        [Programada] = [Confirmada, Cancelada],
        [Confirmada] = [Completada, Cancelada]
    };

    public static bool PuedeCambiar(string desde, string hacia) =>
        Transiciones.TryGetValue(desde, out var destinos) && destinos.Contains(hacia);
}
