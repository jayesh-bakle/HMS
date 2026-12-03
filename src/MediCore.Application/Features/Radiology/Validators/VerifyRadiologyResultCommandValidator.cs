using FluentValidation;
using MediCore.Application.Features.Radiology.Commands;

namespace MediCore.Application.Features.Radiology.Validators
{
    public class VerifyRadiologyResultCommandValidator : AbstractValidator<VerifyRadiologyResultCommand>
    {
        public VerifyRadiologyResultCommandValidator()
        {
            RuleFor(x => x.RadiologyResultId)
                .NotEmpty().WithMessage("Radiology result ID is required");

            RuleFor(x => x.VerifiedBy)
                .NotEmpty().WithMessage("Verified by is required");
        }
    }
}
