using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace SaludTotal.API.Configurations;

public static class ApiBehaviorConfiguration
{
    // Si el cuerpo supera el límite (RequestSizeLimit), el model binding lo reporta como 400.
    // Aquí lo convertimos en 413 PAYLOAD_TOO_LARGE con ProblemDetails.
    public static IMvcBuilder AddRespuesta413(this IMvcBuilder mvc)
    {
        return mvc.ConfigureApiBehaviorOptions(options =>
        {
            var respuestaPorDefecto = options.InvalidModelStateResponseFactory;

            options.InvalidModelStateResponseFactory = ctx =>
            {
                var http = ctx.HttpContext;
                var limite = http.Features.Get<IHttpMaxRequestBodySizeFeature>()?.MaxRequestBodySize;

                if (limite is null || http.Request.ContentLength is null || http.Request.ContentLength <= limite)
                    return respuestaPorDefecto(ctx);

                var problem = http.RequestServices.GetRequiredService<ProblemDetailsFactory>().CreateProblemDetails(
                    http,
                    statusCode: StatusCodes.Status413PayloadTooLarge,
                    title: "Archivo demasiado grande",
                    detail: "El cuerpo de la solicitud supera el tamaño permitido.");
                problem.Extensions["errorCode"] = "PAYLOAD_TOO_LARGE";

                return new ObjectResult(problem) { StatusCode = StatusCodes.Status413PayloadTooLarge };
            };
        });
    }
}
