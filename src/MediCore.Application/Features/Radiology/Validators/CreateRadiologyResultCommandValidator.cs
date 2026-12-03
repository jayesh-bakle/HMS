using FluentValidation;
using MediCore.Application.Features.Radiology.Commands;

namespace MediCore.Application.Features.Radiology.Validators
{
    public class CreateRadiologyResultCommandValidator : AbstractValidator<CreateRadiologyResultCommand>
    {
        public CreateRadiologyResultCommandValidator()
        {
            RuleFor(x => x.RadiologyOrderItemId)
                .NotEmpty().WithMessage("Radiology order item ID is required");

            RuleFor(x => x.Findings)
                .NotEmpty().WithMessage("Findings are required")
                .MaximumLength(5000).WithMessage("Findings must not exceed 5000 characters");

            RuleFor(x => x.Impression)
                .MaximumLength(2000).WithMessage("Impression must not exceed 2000 characters");

            RuleFor(x => x.Recommendations)
                .MaximumLength(2000).WithMessage("Recommendations must not exceed 2000 characters");

            RuleFor(x => x.ReportedBy)
                .NotEmpty().WithMessage("Reported by is required")
                .MaximumLength(100).WithMessage("Reported by must not exceed 100 characters");

            RuleForEach(x => x.ImageUrls).Must(url => Uri.IsWellFormedUriString(url, UriKind.Absolute))
                .WithMessage("Invalid image URL format");

            RuleFor(x => x.Notes)
                .MaximumLength(1000).WithMessage("Notes must not exceed 1000 characters");
        }
    }
}
