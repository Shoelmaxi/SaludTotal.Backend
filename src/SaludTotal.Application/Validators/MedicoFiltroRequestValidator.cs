using FluentValidation;
using SaludTotal.Application.DTOs.Requests;

namespace SaludTotal.Application.Validators;

public class MedicoFiltroRequestValidator : PaginacionValidator<MedicoFiltroRequest>
{
    public MedicoFiltroRequestValidator()
    {
        RuleFor(x => x.Nombre)
        .MaximumLength(150).WithMessage("El nombre no puede superar 150 caracteres.");
    }
}