using FluentValidation;
using MediCore.Application.Features.Inventory.Commands;

namespace MediCore.Application.Features.Inventory.Validators
{
    public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product name is required")
                .MaximumLength(200).WithMessage("Product name must not exceed 200 characters");

            RuleFor(x => x.Category)
                .MaximumLength(100).WithMessage("Category must not exceed 100 characters");

            RuleFor(x => x.SubCategory)
                .MaximumLength(100).WithMessage("Sub-category must not exceed 100 characters");

            RuleFor(x => x.Unit)
                .MaximumLength(50).WithMessage("Unit must not exceed 50 characters");

            RuleFor(x => x.Manufacturer)
                .MaximumLength(100).WithMessage("Manufacturer must not exceed 100 characters");

            RuleFor(x => x.HSNCode)
                .MaximumLength(50).WithMessage("HSN code must not exceed 50 characters");

            RuleFor(x => x.GSTRate)
                .GreaterThanOrEqualTo(0).WithMessage("GST rate must be greater than or equal to 0")
                .LessThanOrEqualTo(100).WithMessage("GST rate must not exceed 100%");

            RuleFor(x => x.MinStockLevel)
                .GreaterThanOrEqualTo(0).WithMessage("Minimum stock level must be greater than or equal to 0");

            RuleFor(x => x.MaxStockLevel)
                .GreaterThanOrEqualTo(0).WithMessage("Maximum stock level must be greater than or equal to 0");

            RuleFor(x => x.ReorderLevel)
                .GreaterThanOrEqualTo(0).WithMessage("Reorder level must be greater than or equal to 0");

            RuleFor(x => x)
                .Must(x => x.MaxStockLevel >= x.MinStockLevel)
                .WithMessage("Maximum stock level must be greater than or equal to minimum stock level");

            RuleFor(x => x.ReorderLevel)
                .GreaterThanOrEqualTo(0).WithMessage("Reorder level must be greater than or equal to 0")
                .LessThanOrEqualTo(x => x.MinStockLevel).When(x => x.MinStockLevel > 0)
                .WithMessage("Reorder level must be less than or equal to minimum stock level");
        }
    }
}
