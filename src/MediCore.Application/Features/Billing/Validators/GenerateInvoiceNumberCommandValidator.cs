using FluentValidation;
using MediCore.Application.Features.Billing.Commands;

namespace MediCore.Application.Features.Billing.Validators
{
    public class GenerateInvoiceNumberCommandValidator : AbstractValidator<GenerateInvoiceNumberCommand>
    {
        public GenerateInvoiceNumberCommandValidator()
        {
            RuleFor(x => x.HospitalId)
                .NotEmpty().WithMessage("Hospital ID is required");
        }
    }
}
