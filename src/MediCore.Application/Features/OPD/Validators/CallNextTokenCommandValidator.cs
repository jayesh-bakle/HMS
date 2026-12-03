using FluentValidation;
using MediCore.Application.Features.OPD.Commands;

namespace MediCore.Application.Features.OPD.Validators
{
    public class CallNextTokenCommandValidator : AbstractValidator<CallNextTokenCommand>
    {
        public CallNextTokenCommandValidator()
        {
            RuleFor(x => x.DoctorId)
                .NotEmpty().WithMessage("Doctor ID is required");

            RuleFor(x => x.TokenDate)
                .NotEmpty().WithMessage("Token date is required")
                .GreaterThanOrEqualTo(DateTime.Today).WithMessage("Token date cannot be in the past");
        }
    }
}
