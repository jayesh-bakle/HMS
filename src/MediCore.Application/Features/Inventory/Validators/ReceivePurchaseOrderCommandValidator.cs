using FluentValidation;
using MediCore.Application.Features.Inventory.Commands;

namespace MediCore.Application.Features.Inventory.Validators
{
    public class ReceivePurchaseOrderCommandValidator : AbstractValidator<ReceivePurchaseOrderCommand>
    {
        public ReceivePurchaseOrderCommandValidator()
        {
            RuleFor(x => x.PurchaseOrderId)
                .NotEmpty().WithMessage("Purchase order ID is required");

            RuleFor(x => x.ReceivedDate)
                .NotEmpty().WithMessage("Received date is required")
                .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Received date cannot be in the future");

            RuleForEach(x => x.Items).SetValidator(new ReceivePurchaseOrderItemRequestValidator());
        }
    }

    public class ReceivePurchaseOrderItemRequestValidator : AbstractValidator<ReceivePurchaseOrderItemRequest>
    {
        public ReceivePurchaseOrderItemRequestValidator()
        {
            RuleFor(x => x.PurchaseOrderItemId)
                .NotEmpty().WithMessage("Purchase order item ID is required");

            RuleFor(x => x.ReceivedQuantity)
                .GreaterThan(0).WithMessage("Received quantity must be greater than 0");

            RuleFor(x => x.UnitPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Unit price must be greater than or equal to 0");

            RuleFor(x => x.DiscountAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Discount amount must be greater than or equal to 0");

            RuleFor(x => x.TaxAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Tax amount must be greater than or equal to 0");
        }
    }
}
