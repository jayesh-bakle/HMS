using FluentValidation;
using MediCore.Application.Features.Laboratory.Commands;

namespace MediCore.Application.Features.Laboratory.Validators
{
    public class CreateLabResultCommandValidator : AbstractValidator<CreateLabResultCommand>
    {
        public CreateLabResultCommandValidator()
        {
            RuleFor(x => x.LabOrderItemId)
                .NotEmpty().WithMessage("Lab order item ID is required");

            RuleFor(x => x.LabSampleId)
                .NotEmpty().WithMessage("Lab sample ID is required");

            RuleFor(x => x.ResultValue)
                .NotEmpty().WithMessage("Result value is required")
                .MaximumLength(500).WithMessage("Result value must not exceed 500 characters");

            RuleFor(x => x.ResultText)
                .MaximumLength(2000).WithMessage("Result text must not exceed 2000 characters");

            RuleFor(x => x.VerifiedBy)
                .MaximumLength(100).WithMessage("Verified by must not exceed 100 characters");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters");
        }
    }
}
