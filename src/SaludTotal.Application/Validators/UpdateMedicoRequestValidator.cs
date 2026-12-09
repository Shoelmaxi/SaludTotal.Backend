using System;
using FluentValidation;

namespace SaludTotal.Application.Validators;

public class UpdateMedicoRequestValidator : AbstractValidator<UpdateMedicoRequest>
{
    public UpdateMedicoRequestValidator()
    {
        RuleFor(m => m.NombreCompleto)
        .NotEmpty().WithMessage("El nombre completo es obligatorio.")
        .MaximumLength(150).WithMessage("El nombre completo no puede superar 150 caracteres.");

        RuleFor(m => m.Email)
        .NotEmpty().WithMessage("El email es obligatorio.")
        .EmailAddress().WithMessage("El email no tiene un formato válido.")
        .MaximumLength(254).WithMessage("El email no puede superar 254 caracteres.");

        RuleFor(m => m.Telefono)
        .MaximumLength(30).WithMessage("El teléfono no puede superar 30 caracteres.");

        RuleFor(m => m.EspecialidadId)
        .GreaterThan(0).WithMessage("La especialidad es obligatoria.");
    }
}
