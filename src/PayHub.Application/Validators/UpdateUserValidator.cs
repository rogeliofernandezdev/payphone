using FluentValidation;
using PayHub.Application.DTOs;

namespace PayHub.Application.Validators;

public class UpdateUserValidator : AbstractValidator<UpdateUserDto>
{
    public UpdateUserValidator()
    {
        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("El email debe tener un formato válido")
            .MaximumLength(255).WithMessage("El email no puede exceder 255 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.Password)
            .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres")
            .MaximumLength(100).WithMessage("La contraseña no puede exceder 100 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Password));

        RuleFor(x => x.Name)
            .Length(1, 100).WithMessage("El nombre debe tener entre 1 y 100 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Name));
    }
}