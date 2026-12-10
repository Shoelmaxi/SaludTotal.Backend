using FluentValidation;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;
using SaludTotal.Application.Exceptions;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Application.Interfaces.Security;
using SaludTotal.Application.Interfaces.Services;

namespace SaludTotal.Application.Services;

public class AuthService : IAuthService
{
    private readonly IClienteApiRepository _clientes;
    private readonly IUsuarioRepository _usuarios;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenGenerator _jwt;
    private readonly IValidator<TokenRequest> _validator;

    public AuthService(IClienteApiRepository clientes, IUsuarioRepository usuarios, IPasswordHasher hasher, IJwtTokenGenerator jwt, IValidator<TokenRequest> validator)
    {
        _clientes = clientes;
        _usuarios = usuarios;
        _hasher = hasher;
        _jwt = jwt;
        _validator = validator;
    }

    public async Task<TokenResponse> GenerarTokenAsync(TokenRequest request, CancellationToken ct = default)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        var cliente = await _clientes.GetByClienteIdAsync(request.ClientId.Trim(), ct);
        if (cliente is null || !cliente.Activo || !_hasher.Verify(request.ClientKey, cliente.SecretoHash))
            throw CredencialesInvalidas();

        var usuario = await _usuarios.GetByNombreUsuarioAsync(request.NombreUsuario.Trim().ToLower(), ct);
        if (usuario is null || !usuario.Activo || !_hasher.Verify(request.Password, usuario.PasswordHash))
            throw CredencialesInvalidas();

        return _jwt.Generar(usuario, cliente.ClienteId);
    }

    private static NoAutenticadoException CredencialesInvalidas() =>
        new("CREDENCIALES_INVALIDAS", "Las credenciales no son válidas.");
}