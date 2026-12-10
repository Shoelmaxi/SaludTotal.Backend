using Microsoft.Extensions.Diagnostics.HealthChecks;
using SaludTotal.Infrastructure.Persistence.Context;

namespace SaludTotal.API.HealthChecks;

public class BaseDatosHealthCheck : IHealthCheck
{
    private readonly ApplicationDbContext _db;

    public BaseDatosHealthCheck(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken ct = default)
    {
        return await _db.Database.CanConnectAsync(ct)
            ? HealthCheckResult.Healthy("Base de datos disponible.")
            : HealthCheckResult.Unhealthy("No se pudo conectar a la base de datos.");
    }
}
