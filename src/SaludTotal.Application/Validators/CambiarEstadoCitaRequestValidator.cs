using FluentValidation;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Domain.Constants;

namespace SaludTotal.Application.Validators;

public class CambiarEstadoCitaRequestValidator : AbstractValidator<CambiarEstadoCitaRequest>
{
    public CambiarEstadoCitaRequestValidator()
    {
        RuleFor(c => c.Estado)
        .Cascade(CascadeMode.Stop)
        .NotEmpty().WithMessage("El estado es obligatorio.")
        .Must(e => EstadosCita.Todos.Contains(e)).WithMessage($"El estado debe ser uno de: {string.Join(", ", EstadosCita.Todos)}.");
    }
}
