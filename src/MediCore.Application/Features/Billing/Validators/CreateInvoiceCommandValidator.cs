using FluentValidation;
using MediCore.Application.Features.Billing.Commands;

namespace MediCore.Application.Features.Billing.Validators
{
    public class CreateInvoiceCommandValidator : AbstractValidator<CreateInvoiceCommand>
    {
        public CreateInvoiceCommandValidator()
        {
            RuleFor(x => x.PatientId)
                .NotEmpty().WithMessage("Patient ID is required");

            RuleFor(x => x.InvoiceNumber)
                .NotEmpty().WithMessage("Invoice number is required")
                .MaximumLength(50).WithMessage("Invoice number must not exceed 50 characters");

            RuleFor(x => x.InvoiceDate)
                .NotEmpty().WithMessage("Invoice date is required")
                .LessThanOrEqualTo(DateTime.Today).WithMessage("Invoice date cannot be in the future");

            RuleFor(x => x.TotalAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Total amount must be greater than or equal to 0");

            RuleFor(x => x.PaidAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Paid amount must be greater than or equal to 0");

            RuleFor(x => x.BalanceAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Balance amount must be greater than or equal to 0");

            RuleFor(x => x.Status)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Pending", "Paid", "Partial", "Cancelled", "Refunded" }.Contains(x))
                .WithMessage("Invalid invoice status");

            RuleFor(x => x.DueDate)
                .GreaterThanOrEqualTo(DateTime.Today).When(x => x.DueDate.HasValue)
                .WithMessage("Due date cannot be in the past");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters");

            RuleForEach(x => x.Items).SetValidator(new CreateInvoiceItemRequestValidator());
        }
    }

    public class CreateInvoiceItemRequestValidator : AbstractValidator<CreateInvoiceItemRequest>
    {
        public CreateInvoiceItemRequestValidator()
        {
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
