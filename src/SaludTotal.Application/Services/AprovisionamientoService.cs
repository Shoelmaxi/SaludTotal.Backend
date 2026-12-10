using System;
using SaludTotal.Application.DTOs.Responses;
using SaludTotal.Application.Exceptions;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Application.Interfaces.Security;
using SaludTotal.Application.Interfaces.Services;
using SaludTotal.Domain.Constants;
using SaludTotal.Domain.Entities;
using SaludTotal.Domain.Exceptions;

namespace SaludTotal.Application.Services;

public class AprovisionamientoService : IAprovisionamientoService
{

    private readonly IClienteApiRepository _clientes;
    private readonly IUsuarioRepository _usuarios;
    private readonly IPasswordHasher _hasher;
    private readonly ISecretGenerator _generador;

    public AprovisionamientoService(IClienteApiRepository clientes, IUsuarioRepository usuarios, IPasswordHasher hasher, ISecretGenerator generador)
    {
        _clientes = clientes;
        _usuarios = usuarios;
        _hasher = hasher;
        _generador = generador;
    }

    public async Task<ClienteApiCredencialesResponse> CrearClienteAsync(string nombreCliente, CancellationToken ct = default)
    {
        var nombre = nombreCliente.Trim();
        if (await _clientes.ExistsAsync(c => c.NombreCliente == nombre, ct))
            throw new ConflictoException("CLIENTE_EXISTENTE", $"Ya existe un cliente llamado {nombre}");

        var clientKey = _generador.GenerarClientKey();
        var cliente = new ClienteApi
        {
            ClienteId = _generador.GenerarClientId(),
            NombreCliente = nombre,
            SecretoHash = _hasher.Hash(clientKey),
            FechaCreacion = DateTime.UtcNow,
            Activo = true
        };
        _clientes.Add(cliente);
        await _clientes.SaveChangesAsync(ct);
        return new ClienteApiCredencialesResponse { ClientId = cliente.ClienteId, ClientKey = clientKey };
    }

    public async Task<ClienteApiCredencialesResponse> RotarClienteAsync(string clienteId, CancellationToken ct = default)
    {
        var cliente = await ObtenerClienteAsync(clienteId, ct);
        var clientKey = _generador.GenerarClientKey();
        cliente.SecretoHash = _hasher.Hash(clientKey);
        cliente.FechaActualizacion = DateTime.UtcNow;
        await _clientes.SaveChangesAsync(ct);
        return new ClienteApiCredencialesResponse { ClientId = cliente.ClienteId, ClientKey = clientKey };
    }

    public async Task CambiarEstadoClienteAsync(string clienteId, bool activo, CancellationToken ct = default)
    {
        var cliente = await ObtenerClienteAsync(clienteId, ct);
        cliente.Activo = activo;
        cliente.FechaActualizacion = DateTime.UtcNow;
        await _clientes.SaveChangesAsync(ct);
    }

    public async Task CrearAdminAsync(string nombreUsuario, string password, CancellationToken ct = default)
    {
        var nombre = nombreUsuario.Trim().ToLower();
        if (password.Length < 8 || password.Length > 72)
            throw new ReglaNegocioException("PASSWORD_INVALIDA", "La contraseña debe tener entre 8 y 72 caracteres.");
        if (await _usuarios.ExistsAsync(u => u.NombreUsuario == nombre, ct))
            throw new ConflictoException("USUARIO_EXISTENTE", $"Ya existe el usuario {nombre}");

        _usuarios.Add(new Usuario { NombreUsuario = nombre, PasswordHash = _hasher.Hash(password), Rol = Roles.Admin, Activo = true });
        await _usuarios.SaveChangesAsync(ct);
    }

    private async Task<ClienteApi> ObtenerClienteAsync(string clienteId, CancellationToken ct) =>
        await _clientes.GetByClienteIdAsync(clienteId.Trim(), ct)
        ?? throw new RecursoNoEncontradoException("CLIENTE_NO_ENCONTRADO", $"El cliente {clienteId} no existe");
}