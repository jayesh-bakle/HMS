using FluentValidation;
using MediCore.Application.Features.Radiology.Commands;

namespace MediCore.Application.Features.Radiology.Validators
{
    public class CreateRadiologyReportCommandValidator : AbstractValidator<CreateRadiologyReportCommand>
    {
        public CreateRadiologyReportCommandValidator()
        {
            RuleFor(x => x.RadiologyResultId)
                .NotEmpty().WithMessage("Radiology result ID is required");

            RuleFor(x => x.ReportedBy)
                .NotEmpty().WithMessage("Reported by is required")
                .MaximumLength(100).WithMessage("Reported by must not exceed 100 characters");

            RuleFor(x => x.Findings)
                .NotEmpty().WithMessage("Findings are required")
                .MaximumLength(5000).WithMessage("Findings must not exceed 5000 characters");

            RuleFor(x => x.Impression)
                .MaximumLength(2000).When(x => !string.IsNullOrEmpty(x.Impression))
                .WithMessage("Impression must not exceed 2000 characters");

            RuleFor(x => x.Recommendations)
                .MaximumLength(2000).When(x => !string.IsNullOrEmpty(x.Recommendations))
                .WithMessage("Recommendations must not exceed 2000 characters");

            RuleFor(x => x.SignedBy)
                .NotEmpty().WithMessage("Signed by is required")
                .MaximumLength(100).WithMessage("Signed by must not exceed 100 characters");

            RuleForEach(x => x.ImageUrls).Must(url => Uri.IsWellFormedUriString(url, UriKind.Absolute))
                .WithMessage("Invalid image URL format");
        }
    }
}
