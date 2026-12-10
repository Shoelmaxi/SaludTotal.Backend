
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Application.Interfaces.Security;
using SaludTotal.Application.Interfaces.Services;
using SaludTotal.Infrastructure.Persistence.Context;
using SaludTotal.Infrastructure.Persistence.Repositories;
using SaludTotal.Infrastructure.Security.Hashing;
using SaludTotal.Infrastructure.Services.Storage;
using SaludTotal.Infrastructure.Options;
using SaludTotal.Infrastructure.Security.Authentication;
using SaludTotal.Infrastructure.Security.Credentials;

namespace SaludTotal.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SaludTotal") ?? throw new InvalidOperationException("Falta 'ConnectionStrings:SaludTotal'. Configúrala con: dotnet user-secrets set \"ConnectionStrings:SaludTotal\" \"<cadena>\" --project src/SaludTotal.API");

        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString, sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", "maestro")));

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IMedicoRepository, MedicoRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddScoped<IPacienteRepository, PacienteRepository>();
        services.AddScoped<ICitaRepository, CitaRepository>();
        services.AddScoped<IExpedienteRepository, ExpedienteRepository>();
        services.AddSingleton<IFileStorage, LocalFileStorage>();
        services.AddScoped<IClienteApiRepository, ClienteApiRepository>();
        services.AddSingleton<ISecretGenerator, SecretGenerator>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddHttpContextAccessor();
        services.AddScoped<IUsuarioActual, UsuarioActual>();

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(o => o.SigningKey.Length >= 32, "Falta 'Jwt:SigningKey' (mínimo 32 caracteres). Configúrala con: dotnet user-secrets set \"Jwt:SigningKey\" \"<clave>\" --project src/SaludTotal.API")
            .ValidateOnStart();
        
        return services;
    }
}
