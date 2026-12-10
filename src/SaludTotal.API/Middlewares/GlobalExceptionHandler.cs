using System;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SaludTotal.Domain.Exceptions;
using SaludTotal.Application.Exceptions;
using System.Collections.ObjectModel;
using System.Diagnostics;
using FluentValidation;
namespace SaludTotal.API.Middlewares;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IHostEnvironment _env;
    private readonly IProblemDetailsService _problemDetailsService;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment env, IProblemDetailsService problemDetailsService)
    {
        _logger = logger;

        _env = env;

        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception ex, CancellationToken ct)
    {
        var (status, title, errorCode) = ex switch
        {
            RecursoNoEncontradoException e => (404, "Recurso no encontrado", e.ErrorCode),
            ConflictoException e => (409, "Conflicto", e.ErrorCode),
            NoAutenticadoException e => (401, "No autenticado", e.ErrorCode),
            AccesoDenegadoException e => (403, "Acceso denegado", e.ErrorCode),
            ReglaNegocioException e => (400, "Solicitud inválida", e.ErrorCode),
            ValidationException e => (400, "Datos no validos", "VALIDATION_ERROR"),
            TimeoutException => (503, "Servicio no disponible", "SERVICE_UNAVAILABLE"),
            _ => (500, "Error interno", "INTERNAL_ERROR")
        };

        string detail;
        if (ex is ValidationException)
            detail = "Uno o más campos no son válidos.";
        else if (ex is ExceptionManager)
            detail = ex.Message;
        else if (_env.IsDevelopment())
            detail = ex.ToString();
        else
            detail = "Ocurrió un error inesperado.";

        if (status >= 500)
            _logger.LogError(ex, "Error no controlado. TraceId {TraceId}", Activity.Current?.Id ?? http.TraceIdentifier);
        else
            _logger.LogWarning("{ErrorCode}: {Message}", errorCode, ex.Message);

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = http.Request.Path
        };
        
        problem.Extensions["errorCode"] = errorCode;
        if (ex is ValidationException ve)
        {
             problem.Extensions["errors"] = ve.Errors
                .GroupBy(x => x.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage).ToArray());
        }

        http.Response.StatusCode = status;
       return await _problemDetailsService.TryWriteAsync(new
       ProblemDetailsContext
       {
           HttpContext = http,
           ProblemDetails = problem,
           Exception = ex
       });
    }
}
