using FluentValidation;
using MediCore.Application.Features.Laboratory.Commands;

namespace MediCore.Application.Features.Laboratory.Validators
{
    public class CreateLabSampleCommandValidator : AbstractValidator<CreateLabSampleCommand>
    {
        public CreateLabSampleCommandValidator()
        {
            RuleFor(x => x.LabOrderId)
                .NotEmpty().WithMessage("Lab order ID is required");

            RuleFor(x => x.LabTestId)
                .NotEmpty().WithMessage("Lab test ID is required");

            RuleFor(x => x.SampleType)
                .NotEmpty().WithMessage("Sample type is required")
                .MaximumLength(100).WithMessage("Sample type must not exceed 100 characters");

            RuleFor(x => x.ContainerType)
                .MaximumLength(100).WithMessage("Container type must not exceed 100 characters");

            RuleFor(x => x.CollectedBy)
                .MaximumLength(100).WithMessage("Collected by must not exceed 100 characters");

            RuleFor(x => x.CollectedAt)
                .LessThanOrEqualTo(DateTime.UtcNow).When(x => x.CollectedAt.HasValue)
                .WithMessage("Collected date cannot be in the future");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters");
        }
    }
}
