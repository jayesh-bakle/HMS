using FluentValidation;
using MediCore.Application.Features.Laboratory.Commands;

namespace MediCore.Application.Features.Laboratory.Validators
{
    public class VerifyLabResultCommandValidator : AbstractValidator<VerifyLabResultCommand>
    {
        public VerifyLabResultCommandValidator()
        {
            RuleFor(x => x.LabResultId)
                .NotEmpty().WithMessage("Lab result ID is required");

            RuleFor(x => x.VerifiedBy)
                .NotEmpty().WithMessage("Verified by is required");
        }
    }
}
