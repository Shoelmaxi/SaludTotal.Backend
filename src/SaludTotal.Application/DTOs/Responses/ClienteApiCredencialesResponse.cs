using System;

namespace SaludTotal.Application.DTOs.Responses;

public class ClienteApiCredencialesResponse
{
    public string ClientKey { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
}
