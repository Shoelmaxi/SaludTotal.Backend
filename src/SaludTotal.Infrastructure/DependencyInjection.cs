
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SaludTotal.Infrastructure.Persistence.Context;

namespace SaludTotal.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SaludTotal") ?? throw new InvalidOperationException("Falta 'ConnectionStrings:SaludTotal'. Configúrala con: dotnet user-secrets set \"ConnectionStrings:SaludTotal\" \"<cadena>\" --project src/SaludTotal.API");

        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString, sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", "maestro")));

        return services;
    }
}
