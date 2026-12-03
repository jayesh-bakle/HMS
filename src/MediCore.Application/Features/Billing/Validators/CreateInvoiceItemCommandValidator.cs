using FluentValidation;
using MediCore.Application.Features.Billing.Commands;

namespace MediCore.Application.Features.Billing.Validators
{
    public class CreateInvoiceItemCommandValidator : AbstractValidator<CreateInvoiceItemCommand>
    {
        public CreateInvoiceItemCommandValidator()
        {
            RuleFor(x => x.InvoiceId)
                .NotEmpty().WithMessage("Invoice ID is required");

            RuleFor(x => x.ItemType)
                .NotEmpty().WithMessage("Item type is required")
                .MaximumLength(50).WithMessage("Item type must not exceed 50 characters");

            RuleFor(x => x.ItemId)
                .NotEmpty().WithMessage("Item ID is required");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than 0");

            RuleFor(x => x.UnitPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Unit price must be greater than or equal to 0");

            RuleFor(x => x.DiscountAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Discount amount must be greater than or equal to 0");

            RuleFor(x => x.TaxAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Tax amount must be greater than or equal to 0");

            RuleFor(x => x.TotalAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Total amount must be greater than or equal to 0");
        }
    }
}
