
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
        services.AddSingleton<IFileStorage, LocalFileStorage>();
        
        return services;
    }
}
