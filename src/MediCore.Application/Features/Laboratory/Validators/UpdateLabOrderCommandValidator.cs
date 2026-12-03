using FluentValidation;
using MediCore.Application.Features.Laboratory.Commands;

namespace MediCore.Application.Features.Laboratory.Validators
{
    public class UpdateLabOrderCommandValidator : AbstractValidator<UpdateLabOrderCommand>
    {
        public UpdateLabOrderCommandValidator()
        {
            RuleFor(x => x.LabOrderId)
                .NotEmpty().WithMessage("Lab order ID is required");

            RuleFor(x => x.Status)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Ordered", "SampleCollected", "Processing", "Completed", "Cancelled" }.Contains(x))
                .WithMessage("Invalid order status");

            RuleFor(x => x.Priority)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Normal", "Urgent", "Stat" }.Contains(x))
                .WithMessage("Invalid priority level");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters");
        }
    }
}
