using FluentValidation;
using MediCore.Application.Features.Radiology.Commands;

namespace MediCore.Application.Features.Radiology.Validators
{
    public class DeleteRadiologyResultCommandValidator : AbstractValidator<DeleteRadiologyResultCommand>
    {
        public DeleteRadiologyResultCommandValidator()
        {
            RuleFor(x => x.RadiologyResultId)
                .NotEmpty().WithMessage("Radiology result ID is required");
        }
    }
}
