using FluentValidation;
using SaludTotal.Application.DTOs.Requests;

namespace SaludTotal.Application.Validators;

public class UpsertExpedienteRequestValidator : AbstractValidator<UpsertExpedienteRequest>
{
    public UpsertExpedienteRequestValidator()
    {
        RuleFor(e => e.Alergias)
        .MaximumLength(150).WithMessage("Las alergias no pueden superar 150 caracteres.");

        RuleFor(e => e.MedicamentosActuales)
        .MaximumLength(300).WithMessage("Los medicamentos actuales no pueden superar 300 caracteres.");

        RuleFor(e => e.Notas)
        .MaximumLength(4000).WithMessage("Las notas no pueden superar 4000 caracteres.");
    }
}
