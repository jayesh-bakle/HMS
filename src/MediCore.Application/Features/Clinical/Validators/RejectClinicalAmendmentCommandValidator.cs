using FluentValidation;
using MediCore.Application.Features.Clinical.Commands;

namespace MediCore.Application.Features.Clinical.Validators
{
    public class RejectClinicalAmendmentCommandValidator : AbstractValidator<RejectClinicalAmendmentCommand>
    {
        public RejectClinicalAmendmentCommandValidator()
        {
            RuleFor(x => x.AmendmentId)
                .NotEmpty().WithMessage("Amendment ID is required");

            RuleFor(x => x.RejectedBy)
                .NotEmpty().WithMessage("Rejected By is required");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("Rejection reason is required")
                .MaximumLength(500).WithMessage("Reason must not exceed 500 characters");
        }
    }
}
