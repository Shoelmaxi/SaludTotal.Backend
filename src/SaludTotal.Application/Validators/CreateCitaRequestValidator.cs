using FluentValidation;
using SaludTotal.Application.DTOs.Requests;

namespace SaludTotal.Application.Validators;

public class CreateCitaRequestValidator : AbstractValidator<CreateCitaRequest>
{
    public CreateCitaRequestValidator()
    {
        RuleFor(c => c.MedicoId)
        .GreaterThan(0).WithMessage("El médico es obligatorio.");

        RuleFor(c => c.PacienteId)
        .GreaterThan(0).WithMessage("El paciente es obligatorio.");

        RuleFor(c => c.FechaCita)
        .GreaterThan(_ => DateTime.Now).WithMessage("La fecha de la cita debe ser futura.");

        RuleFor(c => c.Motivo)
        .NotEmpty().WithMessage("El motivo es obligatorio.")
        .MaximumLength(300).WithMessage("El motivo no puede superar 300 caracteres.");
    }
}
