using FluentValidation;
using MediCore.Application.Features.Clinical.Commands;

namespace MediCore.Application.Features.Clinical.Validators
{
    public class ApproveClinicalAmendmentCommandValidator : AbstractValidator<ApproveClinicalAmendmentCommand>
    {
        public ApproveClinicalAmendmentCommandValidator()
        {
            RuleFor(x => x.AmendmentId)
                .NotEmpty().WithMessage("Amendment ID is required");

            RuleFor(x => x.ApprovedBy)
                .NotEmpty().WithMessage("Approved By is required");
        }
    }
}
