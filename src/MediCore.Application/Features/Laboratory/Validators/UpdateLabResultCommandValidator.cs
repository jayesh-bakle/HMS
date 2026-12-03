using FluentValidation;
using MediCore.Application.Features.Laboratory.Commands;

namespace MediCore.Application.Features.Laboratory.Validators
{
    public class UpdateLabResultCommandValidator : AbstractValidator<UpdateLabResultCommand>
    {
        public UpdateLabResultCommandValidator()
        {
            RuleFor(x => x.LabResultId)
                .NotEmpty().WithMessage("Lab result ID is required");

            RuleFor(x => x.ResultValue)
                .MaximumLength(500).When(x => !string.IsNullOrEmpty(x.ResultValue))
                .WithMessage("Result value must not exceed 500 characters");

            RuleFor(x => x.ResultText)
                .MaximumLength(2000).WithMessage("Result text must not exceed 2000 characters");

            RuleFor(x => x.VerifiedBy)
                .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.VerifiedBy))
                .WithMessage("Verified by must not exceed 100 characters");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters");
        }
    }
}
