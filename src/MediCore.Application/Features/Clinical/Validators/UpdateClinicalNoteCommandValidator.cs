using FluentValidation;
using MediCore.Application.Features.Clinical.Commands;

namespace MediCore.Application.Features.Clinical.Validators
{
    public class UpdateClinicalNoteCommandValidator : AbstractValidator<UpdateClinicalNoteCommand>
    {
        public UpdateClinicalNoteCommandValidator()
        {
            RuleFor(x => x.ClinicalNoteId)
                .NotEmpty().WithMessage("Clinical Note ID is required");

            RuleFor(x => x.Title)
                .MaximumLength(500).WithMessage("Title must not exceed 500 characters");

            RuleFor(x => x.Tags)
                .Must(x => x == null || x.Count <= 20).WithMessage("Maximum 20 tags allowed");
        }
    }
}
