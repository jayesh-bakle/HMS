using FluentValidation;
using MediCore.Application.Features.IPD.Commands;

namespace MediCore.Application.Features.IPD.Validators
{
    public class TransferPatientCommandValidator : AbstractValidator<TransferPatientCommand>
    {
        public TransferPatientCommandValidator()
        {
            RuleFor(x => x.AdmissionId)
                .NotEmpty().WithMessage("Admission ID is required");

            RuleFor(x => x.FromWardId)
                .NotEmpty().WithMessage("From Ward ID is required");

            RuleFor(x => x.ToWardId)
                .NotEmpty().WithMessage("To Ward ID is required")
                .NotEqual(x => x.FromWardId).WithMessage("From Ward and To Ward cannot be the same");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("Transfer reason is required")
                .MaximumLength(500).WithMessage("Reason must not exceed 500 characters");
        }
    }
}
