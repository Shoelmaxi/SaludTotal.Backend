namespace SaludTotal.API.Configurations;

public static class CorsConfiguration
{
    public const string PoliticaFrontend = "frontend";

    public static IServiceCollection AddCorsConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        var origenes = configuration.GetSection("Cors:OrigenesPermitidos").Get<string[]>() ?? [];

        services.AddCors(options =>
            options.AddPolicy(PoliticaFrontend, policy =>
                policy.WithOrigins(origenes)
                    .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
                    .AllowAnyHeader()));

        return services;
    }
}