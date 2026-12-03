using FluentValidation;
using MediCore.Application.Features.Inventory.Commands;

namespace MediCore.Application.Features.Inventory.Validators
{
    public class CreatePurchaseOrderCommandValidator : AbstractValidator<CreatePurchaseOrderCommand>
    {
        public CreatePurchaseOrderCommandValidator()
        {
            RuleFor(x => x.VendorId)
                .NotEmpty().WithMessage("Vendor ID is required");

            RuleFor(x => x.OrderDate)
                .NotEmpty().WithMessage("Order date is required")
                .LessThanOrEqualTo(DateTime.Today).WithMessage("Order date cannot be in the future");

            RuleFor(x => x.ExpectedDeliveryDate)
                .GreaterThanOrEqualTo(x => x.OrderDate).When(x => x.ExpectedDeliveryDate.HasValue)
                .WithMessage("Expected delivery date must be on or after order date");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters");

            RuleForEach(x => x.Items).SetValidator(new CreatePurchaseOrderItemRequestValidator());
        }
    }

    public class CreatePurchaseOrderItemRequestValidator : AbstractValidator<CreatePurchaseOrderItemRequest>
    {
        public CreatePurchaseOrderItemRequestValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("Product ID is required");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than 0");

            RuleFor(x => x.UnitPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Unit price must be greater than or equal to 0");

            RuleFor(x => x.DiscountAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Discount amount must be greater than or equal to 0");

            RuleFor(x => x.TaxAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Tax amount must be greater than or equal to 0");
        }
    }
}
