using FluentValidation;
using MediCore.Application.Features.Laboratory.Commands;

namespace MediCore.Application.Features.Laboratory.Validators
{
    public class DeleteLabTestCommandValidator : AbstractValidator<DeleteLabTestCommand>
    {
        public DeleteLabTestCommandValidator()
        {
            RuleFor(x => x.LabTestId)
                .NotEmpty().WithMessage("Lab test ID is required");
        }
    }
}
