using FluentValidation;
using MediCore.Application.Features.Inventory.Commands;

namespace MediCore.Application.Features.Inventory.Validators
{
    public class UpdatePurchaseOrderCommandValidator : AbstractValidator<UpdatePurchaseOrderCommand>
    {
        public UpdatePurchaseOrderCommandValidator()
        {
            RuleFor(x => x.PurchaseOrderId)
                .NotEmpty().WithMessage("Purchase order ID is required");

            RuleFor(x => x.Status)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Draft", "Sent", "Confirmed", "Received", "Cancelled" }.Contains(x))
                .WithMessage("Invalid purchase order status");

            RuleFor(x => x.ExpectedDeliveryDate)
                .GreaterThanOrEqualTo(DateTime.Today).When(x => x.ExpectedDeliveryDate.HasValue)
                .WithMessage("Expected delivery date cannot be in the past");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters");
        }
    }
}
