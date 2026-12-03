using FluentValidation;
using MediCore.Application.Features.Laboratory.Commands;

namespace MediCore.Application.Features.Laboratory.Validators
{
    public class UpdateLabTestCommandValidator : AbstractValidator<UpdateLabTestCommand>
    {
        public UpdateLabTestCommandValidator()
        {
            RuleFor(x => x.LabTestId)
                .NotEmpty().WithMessage("Lab test ID is required");

            RuleFor(x => x.Name)
                .MaximumLength(200).When(x => !string.IsNullOrEmpty(x.Name))
                .WithMessage("Test name must not exceed 200 characters");

            RuleFor(x => x.Category)
                .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.Category))
                .WithMessage("Category must not exceed 100 characters");

            RuleFor(x => x.SubCategory)
                .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.SubCategory))
                .WithMessage("Sub-category must not exceed 100 characters");

            RuleFor(x => x.Description)
                .MaximumLength(1000).When(x => !string.IsNullOrEmpty(x.Description))
                .WithMessage("Description must not exceed 1000 characters");

            RuleFor(x => x.Unit)
                .MaximumLength(50).When(x => !string.IsNullOrEmpty(x.Unit))
                .WithMessage("Unit must not exceed 50 characters");

            RuleFor(x => x.ReferenceRangeMin)
                .LessThanOrEqualTo(x => x.ReferenceRangeMax).When(x => x.ReferenceRangeMin.HasValue && x.ReferenceRangeMax.HasValue)
                .WithMessage("Minimum reference range must be less than or equal to maximum");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).When(x => x.Price.HasValue)
                .WithMessage("Price must be greater than or equal to 0");
        }
    }
}
