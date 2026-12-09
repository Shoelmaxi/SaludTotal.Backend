using System;
using FluentValidation;
using SaludTotal.Application.DTOs.Requests;

namespace SaludTotal.Application.Validators;

public class UpdateEspecialidadRequestValidator: AbstractValidator<UpdateEspecialidadRequest>
{
    public UpdateEspecialidadRequestValidator()
    {
        RuleFor(e => e.Nombre)
        .NotEmpty().WithMessage("El nombre es obligatorio.")
        .MaximumLength(100).WithMessage("El nombre no puede superar 100 caracteres.");

        RuleFor(e => e.Descripcion)
        .MaximumLength(500).WithMessage("La descripcion no puede superar 500 caracteres.");
    }
}
