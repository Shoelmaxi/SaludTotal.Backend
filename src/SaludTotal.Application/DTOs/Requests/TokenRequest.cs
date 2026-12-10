using System;

namespace SaludTotal.Application.DTOs.Requests;

public class TokenRequest
{
    public string ClientId { get; set; } = string.Empty;
    public string ClientKey { get; set; } = string.Empty;
    public string NombreUsuario { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}