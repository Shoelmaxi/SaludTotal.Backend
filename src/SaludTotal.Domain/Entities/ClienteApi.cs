using System;

namespace SaludTotal.Domain.Entities;

public class ClienteApi
{
    public int Id { get; set; }
    public string SecretoHash { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
    public bool Activo { get; set; } = true;
    public string ClienteId { get; set; } = string.Empty;
    public string NombreCliente { get; set; } = string.Empty;
}
