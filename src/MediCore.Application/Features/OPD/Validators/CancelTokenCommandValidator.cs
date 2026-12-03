using FluentValidation;
using MediCore.Application.Features.OPD.Commands;

namespace MediCore.Application.Features.OPD.Validators
{
    public class CancelTokenCommandValidator : AbstractValidator<CancelTokenCommand>
    {
        public CancelTokenCommandValidator()
        {
            RuleFor(x => x.TokenId)
                .NotEmpty().WithMessage("Token ID is required");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("Cancellation reason is required")
                .MaximumLength(500).WithMessage("Reason must not exceed 500 characters");
        }
    }
}
