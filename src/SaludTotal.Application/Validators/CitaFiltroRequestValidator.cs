using FluentValidation;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Domain.Constants;

namespace SaludTotal.Application.Validators;

public class CitaFiltroRequestValidator : PaginacionValidator<CitaFiltroRequest>
{
    public CitaFiltroRequestValidator()
    {
        RuleFor(c => c.Estado)
        .Must(e => EstadosCita.Todos.Contains(e)).When(c => c.Estado != null)
        .WithMessage($"El estado debe ser uno de: {string.Join(", ", EstadosCita.Todos)}.");
    }
}
