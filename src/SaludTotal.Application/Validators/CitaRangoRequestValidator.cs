using FluentValidation;
using SaludTotal.Application.DTOs.Requests;

namespace SaludTotal.Application.Validators;

public class CitaRangoRequestValidator : PaginacionValidator<CitaRangoRequest>
{
    public CitaRangoRequestValidator()
    {
        RuleFor(c => c.FechaFin)
        .GreaterThanOrEqualTo(c => c.FechaInicio)
        .When(c => c.FechaInicio.HasValue && c.FechaFin.HasValue)
        .WithMessage("La fecha de fin no puede ser anterior a la fecha de inicio.");
    }
}
