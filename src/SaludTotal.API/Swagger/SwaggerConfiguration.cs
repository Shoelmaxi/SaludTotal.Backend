using Microsoft.OpenApi;

namespace SaludTotal.API.Swagger;

public static class SwaggerConfiguration
{
    public const string EsquemaBearer = "Bearer";

    public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "SaludTotal API",
                Version = "v1",
                Description = "1) Pide un token en POST /api/v1/auth/token con tu clientId, clientKey, nombreUsuario y password. " +
                              "2) Copia el accessToken. 3) Presiona Authorize y pégalo (sin escribir 'Bearer')."
            });

            options.AddSecurityDefinition(EsquemaBearer, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "accessToken obtenido en POST /api/v1/auth/token."
            });

            options.OperationFilter<AuthorizeOperationFilter>();
        });

        return services;
    }
}