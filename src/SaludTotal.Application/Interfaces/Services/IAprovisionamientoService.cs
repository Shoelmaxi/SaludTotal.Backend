using System;
using SaludTotal.Application.DTOs.Responses;

namespace SaludTotal.Application.Interfaces.Services;

public interface IAprovisionamientoService
{
    Task<ClienteApiCredencialesResponse> CrearClienteAsync(string nombreCliente);
    Task<ClienteApiCredencialesResponse> RotarClienteAsync(string clienteId);
    Task CambiarEstadoClienteAsync(string clienteId, bool activo);
    Task CrearAdminAsync(string nombreUsuario, string password);
}
