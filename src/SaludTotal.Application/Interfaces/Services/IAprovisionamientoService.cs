using System;
using SaludTotal.Application.DTOs.Responses;

namespace SaludTotal.Application.Interfaces.Services;

public interface IAprovisionamientoService
{
    Task<ClienteApiCredencialesResponse> CrearClienteAsync(string nombreCliente, CancellationToken ct = default);
    Task<ClienteApiCredencialesResponse> RotarClienteAsync(string clienteId, CancellationToken ct = default);
    Task CambiarEstadoClienteAsync(string clienteId, bool activo, CancellationToken ct = default);
    Task CrearAdminAsync(string nombreUsuario, string password, CancellationToken ct = default);
}
