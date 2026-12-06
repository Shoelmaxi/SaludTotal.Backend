using System;
using SaludTotal.Domain.Constants;

namespace SaludTotal.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }
    public int? MedicoId { get; set; }
    public Medico? Medico { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public string NombreUsuario { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}
