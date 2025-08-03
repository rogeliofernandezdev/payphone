using FluentValidation;
using PayHub.Application.DTOs;

namespace PayHub.Application.Validators;

public class TransferValidator : AbstractValidator<TransferDto>
{
    public TransferValidator()
    {
        RuleFor(x => x.FromWalletId)
            .GreaterThan(0).WithMessage("El ID de la billetera origen debe ser mayor a cero");

        RuleFor(x => x.ToWalletId)
            .GreaterThan(0).WithMessage("El ID de la billetera destino debe ser mayor a cero")
            .NotEqual(x => x.FromWalletId).WithMessage("La billetera origen y destino no pueden ser la misma");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("El monto debe ser mayor a cero");
    }
}