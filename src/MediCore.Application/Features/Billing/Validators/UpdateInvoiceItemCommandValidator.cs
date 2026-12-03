using FluentValidation;
using MediCore.Application.Features.Billing.Commands;

namespace MediCore.Application.Features.Billing.Validators
{
    public class UpdateInvoiceItemCommandValidator : AbstractValidator<UpdateInvoiceItemCommand>
    {
        public UpdateInvoiceItemCommandValidator()
        {
            RuleFor(x => x.InvoiceItemId)
                .NotEmpty().WithMessage("Invoice Item ID is required");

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
