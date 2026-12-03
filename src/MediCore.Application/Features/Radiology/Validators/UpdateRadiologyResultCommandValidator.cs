using FluentValidation;
using MediCore.Application.Features.Radiology.Commands;

namespace MediCore.Application.Features.Radiology.Validators
{
    public class UpdateRadiologyResultCommandValidator : AbstractValidator<UpdateRadiologyResultCommand>
    {
        public UpdateRadiologyResultCommandValidator()
        {
            RuleFor(x => x.RadiologyResultId)
                .NotEmpty().WithMessage("Radiology result ID is required");

            RuleFor(x => x.Findings)
                .MaximumLength(5000).When(x => !string.IsNullOrEmpty(x.Findings))
                .WithMessage("Findings must not exceed 5000 characters");

            RuleFor(x => x.Impression)
                .MaximumLength(2000).When(x => !string.IsNullOrEmpty(x.Impression))
                .WithMessage("Impression must not exceed 2000 characters");

            RuleFor(x => x.Recommendations)
                .MaximumLength(2000).When(x => !string.IsNullOrEmpty(x.Recommendations))
                .WithMessage("Recommendations must not exceed 2000 characters");

            RuleForEach(x => x.ImageUrls).Must(url => Uri.IsWellFormedUriString(url, UriKind.Absolute))
                .WithMessage("Invalid image URL format");

            RuleFor(x => x.Notes)
                .MaximumLength(1000).WithMessage("Notes must not exceed 1000 characters");
        }
    }
}
