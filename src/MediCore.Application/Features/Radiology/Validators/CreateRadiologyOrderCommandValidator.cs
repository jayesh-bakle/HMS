using FluentValidation;
using MediCore.Application.Features.Radiology.Commands;

namespace MediCore.Application.Features.Radiology.Validators
{
    public class CreateRadiologyOrderCommandValidator : AbstractValidator<CreateRadiologyOrderCommand>
    {
        public CreateRadiologyOrderCommandValidator()
        {
            RuleFor(x => x.PatientId)
                .NotEmpty().WithMessage("Patient ID is required");

            RuleFor(x => x.DoctorId)
                .NotEmpty().WithMessage("Doctor ID is required");

            RuleFor(x => x.OrderDate)
                .NotEmpty().WithMessage("Order date is required")
                .LessThanOrEqualTo(DateTime.Today).WithMessage("Order date cannot be in the future");

            RuleFor(x => x.Status)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Ordered", "Scheduled", "InProgress", "Completed", "Cancelled" }.Contains(x))
                .WithMessage("Invalid order status");

            RuleFor(x => x.Priority)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Normal", "Urgent", "Stat" }.Contains(x))
                .WithMessage("Invalid priority level");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters");

            RuleForEach(x => x.Items).SetValidator(new CreateRadiologyOrderItemRequestValidator());
        }
    }

    public class CreateRadiologyOrderItemRequestValidator : AbstractValidator<CreateRadiologyOrderItemRequest>
    {
        public CreateRadiologyOrderItemRequestValidator()
        {
            RuleFor(x => x.RadiologyTestId)
                .NotEmpty().WithMessage("Radiology test ID is required");
        }
    }
}
