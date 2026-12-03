using FluentValidation;
using MediCore.Application.Features.Radiology.Commands;

namespace MediCore.Application.Features.Radiology.Validators
{
    public class CreateRadiologyTestCommandValidator : AbstractValidator<CreateRadiologyTestCommand>
    {
        public CreateRadiologyTestCommandValidator()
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

            RuleFor(x => x.BodyPart)
                .MaximumLength(50).WithMessage("Body part must not exceed 50 characters");

            RuleFor(x => x.Modality)
                .MaximumLength(50).WithMessage("Modality must not exceed 50 characters");

            RuleFor(x => x.PreparationInstructions)
                .MaximumLength(1000).WithMessage("Preparation instructions must not exceed 1000 characters");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price must be greater than or equal to 0");
        }
    }
}
