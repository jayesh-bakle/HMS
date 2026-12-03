using FluentValidation;
using MediCore.Application.Features.Billing.Commands;

namespace MediCore.Application.Features.Billing.Validators
{
    public class VoidInvoiceCommandValidator : AbstractValidator<VoidInvoiceCommand>
    {
        public VoidInvoiceCommandValidator()
        {
            RuleFor(x => x.InvoiceId)
                .NotEmpty().WithMessage("Invoice ID is required");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("Void reason is required")
                .MaximumLength(500).WithMessage("Reason must not exceed 500 characters");
        }
    }
}
