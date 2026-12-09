using FluentValidation;
using SaludTotal.Application.Common;
using SaludTotal.Application.DTOs.Common;

namespace SaludTotal.Application.Validators;

public abstract class PaginacionValidator<T> : AbstractValidator<T> where T : PaginacionRequest
{
    protected PaginacionValidator()
    {
        RuleFor(x => x.Pagina)
        .GreaterThanOrEqualTo(1).WithMessage("La página debe ser 1 o mayor.");

        RuleFor(x => x.TamanoPagina)
        .InclusiveBetween(1, Paginacion.TamanoMaximo)
        .WithMessage($"El tamaño de página debe estar entre 1 y {Paginacion.TamanoMaximo}.");
    }
}