using System;
using FluentValidation;
using SaludTotal.Application.DTOs.Requests;

namespace SaludTotal.Application.Validators;

public class PacienteFiltroRequestValidator : PaginacionValidator<PacienteFiltroRequest>
{
    public PacienteFiltroRequestValidator()
    {
        RuleFor(p => p.Busqueda)
        .MaximumLength(254);
    }
}
