using FluentValidation;
using MediCore.Application.Features.Radiology.Commands;

namespace MediCore.Application.Features.Radiology.Validators
{
    public class DeleteRadiologyOrderCommandValidator : AbstractValidator<DeleteRadiologyOrderCommand>
    {
        public DeleteRadiologyOrderCommandValidator()
        {
            RuleFor(x => x.RadiologyOrderId)
                .NotEmpty().WithMessage("Radiology order ID is required");
        }
    }
}
