using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SaludTotal.Application.Interfaces.Services;
using SaludTotal.Application.Services;

namespace SaludTotal.Application;


public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<IEspecialidadService, EspecialidadService>();
        services.AddScoped<IMedicoService, MedicoService>();
        services.AddScoped<IPacienteService, PacienteService>();
        services.AddScoped<ICitaService, CitaService>();
        services.AddScoped<IExpedienteService, ExpedienteService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAprovisionamientoService, AprovisionamientoService>();
        return services;
    }
}
