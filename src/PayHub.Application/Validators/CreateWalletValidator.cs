using FluentValidation;
using PayHub.Application.DTOs;

namespace PayHub.Application.Validators;

public class CreateWalletValidator : AbstractValidator<CreateWalletDto>
{
    public CreateWalletValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("El ID de usuario es requerido y debe ser mayor a cero");

        RuleFor(x => x.InitialBalance)
            .GreaterThanOrEqualTo(0).WithMessage("El saldo inicial debe ser mayor o igual a cero");
    }
}