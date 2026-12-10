using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SaludTotal.Application.DTOs.Responses;
using SaludTotal.Application.Interfaces.Security;
using SaludTotal.Domain.Entities;
using SaludTotal.Infrastructure.Options;

namespace SaludTotal.Infrastructure.Security.Authentication;

public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly JwtOptions _options;

    public JwtTokenGenerator(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public TokenResponse Generar(Usuario usuario, string clienteId)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("client_id", clienteId),
            new("role", usuario.Rol)
        };

        if (usuario.MedicoId is not null)
            claims.Add(new Claim("medico_id", usuario.MedicoId.Value.ToString()));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
        var expira = DateTime.UtcNow.AddMinutes(_options.ExpiracionMinutos);

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            Expires = expira,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return new TokenResponse
        {
            AccessToken = new JsonWebTokenHandler().CreateToken(descriptor),
            TokenType = "Bearer",
            ExpiresIn = _options.ExpiracionMinutos * 60
        };
    }
}