using FluentValidation;
using MediCore.Application.Features.Billing.Commands;

namespace MediCore.Application.Features.Billing.Validators
{
    public class UpdateInvoiceCommandValidator : AbstractValidator<UpdateInvoiceCommand>
    {
        public UpdateInvoiceCommandValidator()
        {
            RuleFor(x => x.InvoiceId)
                .NotEmpty().WithMessage("Invoice ID is required");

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
        }
    }
}
