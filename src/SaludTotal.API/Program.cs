using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using SaludTotal.API.Middlewares;
using SaludTotal.Application;
using SaludTotal.Infrastructure;
using SaludTotal.Infrastructure.Persistence.Context;
using SaludTotal.Infrastructure.Persistence.Seeders;
using SaludTotal.API.Configurations;
using SaludTotal.API.Extensions;
using SaludTotal.API.Swagger;
using SaludTotal.API.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails =ctx =>
    {
        var http = ctx.HttpContext;
        var problem = ctx.ProblemDetails;

        problem.Instance ??= http.Request.Path;
        problem.Extensions["traceId"] = Activity.Current?.Id ?? http.TraceIdentifier;

        problem.Extensions.TryAdd("errorCode", problem.Status switch
        {
            400 => "BAD_REQUEST",
            401 => "UNAUTHORIZED",
            403 => "FORBIDDEN",
            404 => "NOT_FOUND",
            413 => "PAYLOAD_TOO_LARGE",
            415 => "UNSUPPORTED_MEDIA_TYPE",
            429 => "TOO_MANY_REQUESTS",
            503 => "SERVICE_UNAVAILABLE",
            _ => "INTERNAL_ERROR"
        });

    };
});

builder.Services.AddMemoryCache();


builder.Services.AddControllers(o => o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    .AddRespuesta413();
builder.Services.AddRouting(o => o.LowercaseUrls = true);
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerConfiguration();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddRateLimitConfiguration();
builder.Services.AddCorsConfiguration(builder.Configuration);
builder.Services.AddHealthChecks()
    .AddCheck<BaseDatosHealthCheck>("baseDatos");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    await context.Database.MigrateAsync();
    await DataSeeder.SeedDataAsync(context);
}

if (await app.EjecutarCliAsync(args))
    return;

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseHttpsRedirection();

app.UseCors(CorsConfiguration.PoliticaFrontend);
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();

app.Run();
