using FluentValidation;
using MediCore.Application.Features.Laboratory.Commands;

namespace MediCore.Application.Features.Laboratory.Validators
{
    public class DeleteLabOrderCommandValidator : AbstractValidator<DeleteLabOrderCommand>
    {
        public DeleteLabOrderCommandValidator()
        {
            RuleFor(x => x.LabOrderId)
                .NotEmpty().WithMessage("Lab order ID is required");
        }
    }
}
