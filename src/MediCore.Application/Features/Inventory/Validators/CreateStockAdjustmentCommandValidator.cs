using FluentValidation;
using MediCore.Application.Features.Inventory.Commands;

namespace MediCore.Application.Features.Inventory.Validators
{
    public class CreateStockAdjustmentCommandValidator : AbstractValidator<CreateStockAdjustmentCommand>
    {
        public CreateStockAdjustmentCommandValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("Product ID is required");

            RuleFor(x => x.AdjustmentType)
                .NotEmpty().WithMessage("Adjustment type is required")
                .Must(x => new[] { "In", "Out", "Damage", "Expired", "Theft", "Correction" }.Contains(x))
                .WithMessage("Invalid adjustment type");

            RuleFor(x => x.Quantity)
                .NotEqual(0).WithMessage("Quantity cannot be zero");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("Reason is required")
                .MaximumLength(500).WithMessage("Reason must not exceed 500 characters");

            RuleFor(x => x.ReferenceNumber)
                .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.ReferenceNumber))
                .WithMessage("Reference number must not exceed 100 characters");
        }
    }
}
