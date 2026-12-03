using FluentValidation;
using MediCore.Application.Features.Radiology.Commands;

namespace MediCore.Application.Features.Radiology.Validators
{
    public class UpdateRadiologyOrderCommandValidator : AbstractValidator<UpdateRadiologyOrderCommand>
    {
        public UpdateRadiologyOrderCommandValidator()
        {
            RuleFor(x => x.RadiologyOrderId)
                .NotEmpty().WithMessage("Radiology order ID is required");

            RuleFor(x => x.Status)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Ordered", "Scheduled", "InProgress", "Completed", "Cancelled" }.Contains(x))
                .WithMessage("Invalid order status");

            RuleFor(x => x.Priority)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Normal", "Urgent", "Stat" }.Contains(x))
                .WithMessage("Invalid priority level");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters");
        }
    }
}
