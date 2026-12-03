using FluentValidation;
using MediCore.Application.Features.Radiology.Commands;

namespace MediCore.Application.Features.Radiology.Validators
{
    public class DeleteRadiologyTestCommandValidator : AbstractValidator<DeleteRadiologyTestCommand>
    {
        public DeleteRadiologyTestCommandValidator()
        {
            RuleFor(x => x.RadiologyTestId)
                .NotEmpty().WithMessage("Radiology test ID is required");
        }
    }
}
