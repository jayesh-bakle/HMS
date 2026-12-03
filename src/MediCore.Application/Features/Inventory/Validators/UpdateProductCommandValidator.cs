using FluentValidation;
using MediCore.Application.Features.Inventory.Commands;

namespace MediCore.Application.Features.Inventory.Validators
{
    public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductCommandValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("Product ID is required");

            RuleFor(x => x.Name)
                .MaximumLength(200).When(x => !string.IsNullOrEmpty(x.Name))
                .WithMessage("Product name must not exceed 200 characters");

            RuleFor(x => x.Category)
                .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.Category))
                .WithMessage("Category must not exceed 100 characters");

            RuleFor(x => x.SubCategory)
                .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.SubCategory))
                .WithMessage("Sub-category must not exceed 100 characters");

            RuleFor(x => x.Unit)
                .MaximumLength(50).When(x => !string.IsNullOrEmpty(x.Unit))
                .WithMessage("Unit must not exceed 50 characters");

            RuleFor(x => x.Manufacturer)
                .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.Manufacturer))
                .WithMessage("Manufacturer must not exceed 100 characters");

            RuleFor(x => x.HSNCode)
                .MaximumLength(50).When(x => !string.IsNullOrEmpty(x.HSNCode))
                .WithMessage("HSN code must not exceed 50 characters");

            RuleFor(x => x.GSTRate)
                .GreaterThanOrEqualTo(0).When(x => x.GSTRate.HasValue)
                .WithMessage("GST rate must be greater than or equal to 0")
                .LessThanOrEqualTo(100).When(x => x.GSTRate.HasValue)
                .WithMessage("GST rate must not exceed 100%");

            RuleFor(x => x.MinStockLevel)
                .GreaterThanOrEqualTo(0).When(x => x.MinStockLevel.HasValue)
                .WithMessage("Minimum stock level must be greater than or equal to 0");

            RuleFor(x => x.MaxStockLevel)
                .GreaterThanOrEqualTo(0).When(x => x.MaxStockLevel.HasValue)
                .WithMessage("Maximum stock level must be greater than or equal to 0");

            RuleFor(x => x.ReorderLevel)
                .GreaterThanOrEqualTo(0).When(x => x.ReorderLevel.HasValue)
                .WithMessage("Reorder level must be greater than or equal to 0");
        }
    }
}
