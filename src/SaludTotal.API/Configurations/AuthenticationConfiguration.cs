using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Infrastructure.Options;

namespace SaludTotal.API.Configurations;

public static class AuthenticationConfiguration
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? throw new InvalidOperationException("Falta la sección 'Jwt' en appsettings.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
                    RoleClaimType = "role",
                    NameClaimType = "sub"
                };
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var clienteId = context.Principal?.FindFirst("client_id")?.Value;
                        var clientes = context.HttpContext.RequestServices.GetRequiredService<IClienteApiRepository>();

                        if (clienteId is null || !await clientes.ExistsAsync(c => c.ClienteId == clienteId && c.Activo))
                            context.Fail("El cliente del token no existe o está desactivado.");
                    }
                };
            });

        services.AddAuthorization();
        return services;
    }
}