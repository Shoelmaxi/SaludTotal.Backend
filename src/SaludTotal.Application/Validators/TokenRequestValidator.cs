using FluentValidation;
using SaludTotal.Application.DTOs.Requests;

namespace SaludTotal.Application.Validators;

public class TokenRequestValidator : AbstractValidator<TokenRequest>
{
    public TokenRequestValidator()
    {
        RuleFor(t => t.ClientId)
        .NotEmpty().WithMessage("El clientId es obligatorio.")
        .MaximumLength(100).WithMessage("El clientId no puede superar 100 caracteres.");

        RuleFor(t => t.ClientKey)
        .NotEmpty().WithMessage("El clientKey es obligatorio.")
        .MaximumLength(100).WithMessage("El clientKey no puede superar 100 caracteres.");

        RuleFor(t => t.NombreUsuario)
        .NotEmpty().WithMessage("El nombre de usuario es obligatorio.")
        .MaximumLength(254).WithMessage("El nombre de usuario no puede superar 254 caracteres.");

        RuleFor(t => t.Password)
        .NotEmpty().WithMessage("La contraseña es obligatoria.")
        .MaximumLength(72).WithMessage("La contraseña no puede superar 72 caracteres.");
    }
}