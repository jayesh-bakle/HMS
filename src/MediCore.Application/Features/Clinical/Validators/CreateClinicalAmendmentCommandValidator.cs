using FluentValidation;
using MediCore.Application.Features.Clinical.Commands;

namespace MediCore.Application.Features.Clinical.Validators
{
    public class CreateClinicalAmendmentCommandValidator : AbstractValidator<CreateClinicalAmendmentCommand>
    {
        public CreateClinicalAmendmentCommandValidator()
        {
            RuleFor(x => x.OriginalClinicalNoteId)
                .NotEmpty().WithMessage("Original Clinical Note ID is required");

            RuleFor(x => x.AmendedBy)
                .NotEmpty().WithMessage("Amended By is required");

            RuleFor(x => x.OriginalContent)
                .NotEmpty().WithMessage("Original Content is required");

            RuleFor(x => x.AmendedContent)
                .NotEmpty().WithMessage("Amended Content is required");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("Reason is required")
                .MaximumLength(500).WithMessage("Reason must not exceed 500 characters");
        }
    }
}
