using FluentValidation;
using MediCore.Application.Features.OPD.Commands;

namespace MediCore.Application.Features.OPD.Validators
{
    public class CompleteTokenCommandValidator : AbstractValidator<CompleteTokenCommand>
    {
        public CompleteTokenCommandValidator()
        {
            RuleFor(x => x.TokenId)
                .NotEmpty().WithMessage("Token ID is required");
        }
    }
}
