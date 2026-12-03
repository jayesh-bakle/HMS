using FluentValidation;
using MediCore.Application.Features.Inventory.Commands;

namespace MediCore.Application.Features.Inventory.Validators
{
    public class CreateStockTransferCommandValidator : AbstractValidator<CreateStockTransferCommand>
    {
        public CreateStockTransferCommandValidator()
        {
            RuleFor(x => x.FromWarehouseId)
                .NotEmpty().WithMessage("From warehouse ID is required");

            RuleFor(x => x.ToWarehouseId)
                .NotEmpty().WithMessage("To warehouse ID is required")
                .NotEqual(x => x.FromWarehouseId).WithMessage("From and To warehouse cannot be the same");

            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("Product ID is required");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than 0");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("Reason is required")
                .MaximumLength(500).WithMessage("Reason must not exceed 500 characters");
        }
    }
}
