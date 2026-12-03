using FluentValidation;
using MediCore.Application.Features.Laboratory.Commands;

namespace MediCore.Application.Features.Laboratory.Validators
{
    public class CreateLabTestCommandValidator : AbstractValidator<CreateLabTestCommand>
    {
        public CreateLabTestCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Test name is required")
                .MaximumLength(200).WithMessage("Test name must not exceed 200 characters");

            RuleFor(x => x.Category)
                .MaximumLength(100).WithMessage("Category must not exceed 100 characters");

            RuleFor(x => x.SubCategory)
                .MaximumLength(100).WithMessage("Sub-category must not exceed 100 characters");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters");

            RuleFor(x => x.Unit)
                .MaximumLength(50).WithMessage("Unit must not exceed 50 characters");

            RuleFor(x => x.ReferenceRangeMin)
                .LessThanOrEqualTo(x => x.ReferenceRangeMax).When(x => x.ReferenceRangeMin.HasValue && x.ReferenceRangeMax.HasValue)
                .WithMessage("Minimum reference range must be less than or equal to maximum");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price must be greater than or equal to 0");
        }
    }
}
