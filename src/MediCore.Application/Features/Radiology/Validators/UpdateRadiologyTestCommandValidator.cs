using FluentValidation;
using MediCore.Application.Features.Radiology.Commands;

namespace MediCore.Application.Features.Radiology.Validators
{
    public class UpdateRadiologyTestCommandValidator : AbstractValidator<UpdateRadiologyTestCommand>
    {
        public UpdateRadiologyTestCommandValidator()
        {
            RuleFor(x => x.RadiologyTestId)
                .NotEmpty().WithMessage("Radiology test ID is required");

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

            RuleFor(x => x.BodyPart)
                .MaximumLength(50).When(x => !string.IsNullOrEmpty(x.BodyPart))
                .WithMessage("Body part must not exceed 50 characters");

            RuleFor(x => x.Modality)
                .MaximumLength(50).When(x => !string.IsNullOrEmpty(x.Modality))
                .WithMessage("Modality must not exceed 50 characters");

            RuleFor(x => x.PreparationInstructions)
                .MaximumLength(1000).When(x => !string.IsNullOrEmpty(x.PreparationInstructions))
                .WithMessage("Preparation instructions must not exceed 1000 characters");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).When(x => x.Price.HasValue)
                .WithMessage("Price must be greater than or equal to 0");
        }
    }
}
