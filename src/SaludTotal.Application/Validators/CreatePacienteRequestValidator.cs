using System;
using FluentValidation;
using SaludTotal.Application.DTOs.Requests;

namespace SaludTotal.Application.Validators;

public class CreatePacienteRequestValidator : AbstractValidator<CreatePacienteRequest>
{
    public CreatePacienteRequestValidator()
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

        RuleFor(p => p.FechaNacimiento)
        .NotEmpty().WithMessage("La fecha de nacimiento es obligatoria.")
        .Must(f => f <= DateOnly.FromDateTime(DateTime.Today)).WithMessage("La fecha de nacimiento no puede ser futura.")
        .Must(f => f >= new DateOnly(1900, 1, 1)).WithMessage("La fecha de nacimiento no es válida.");
    }
}
