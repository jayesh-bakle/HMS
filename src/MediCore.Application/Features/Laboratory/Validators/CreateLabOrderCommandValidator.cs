using FluentValidation;
using MediCore.Application.Features.Laboratory.Commands;

namespace MediCore.Application.Features.Laboratory.Validators
{
    public class CreateLabOrderCommandValidator : AbstractValidator<CreateLabOrderCommand>
    {
        public CreateLabOrderCommandValidator()
        {
            RuleFor(x => x.PatientId)
                .NotEmpty().WithMessage("Patient ID is required");

            RuleFor(x => x.DoctorId)
                .NotEmpty().WithMessage("Doctor ID is required");

            RuleFor(x => x.OrderDate)
                .NotEmpty().WithMessage("Order date is required")
                .LessThanOrEqualTo(DateTime.Today).WithMessage("Order date cannot be in the future");

            RuleFor(x => x.Status)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Ordered", "SampleCollected", "Processing", "Completed", "Cancelled" }.Contains(x))
                .WithMessage("Invalid order status");

            RuleFor(x => x.Priority)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Normal", "Urgent", "Stat" }.Contains(x))
                .WithMessage("Invalid priority level");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters");

            RuleForEach(x => x.Items).SetValidator(new CreateLabOrderItemRequestValidator());
        }
    }

    public class CreateLabOrderItemRequestValidator : AbstractValidator<CreateLabOrderItemRequest>
    {
        public CreateLabOrderItemRequestValidator()
        {
            RuleFor(x => x.LabTestId)
                .NotEmpty().WithMessage("Lab test ID is required");
        }
    }
}
