using FluentValidation;
using MediCore.Application.Features.Billing.Commands;

namespace MediCore.Application.Features.Billing.Validators
{
    public class CreatePaymentCommandValidator : AbstractValidator<CreatePaymentCommand>
    {
        public CreatePaymentCommandValidator()
        {
            RuleFor(x => x.InvoiceId)
                .NotEmpty().WithMessage("Invoice ID is required");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Amount must be greater than 0");

            RuleFor(x => x.PaymentMode)
                .NotEmpty().WithMessage("Payment mode is required")
                .Must(x => new[] { "Cash", "Card", "UPI", "NetBanking", "Cheque", "Insurance", "Other" }.Contains(x))
                .WithMessage("Invalid payment mode");

            RuleFor(x => x.ReferenceNumber)
                .MaximumLength(100).WithMessage("Reference number must not exceed 100 characters");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters");
        }
    }
}
