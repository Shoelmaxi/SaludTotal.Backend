using Microsoft.Extensions.DependencyInjection;
using SaludTotal.Application.Interfaces.Services;
using SaludTotal.Application.Services;

namespace SaludTotal.Application;


public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IEspecialidadService, EspecialidadService>();
        return services;
    }
}
