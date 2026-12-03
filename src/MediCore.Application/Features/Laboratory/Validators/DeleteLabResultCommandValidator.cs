using FluentValidation;
using MediCore.Application.Features.Laboratory.Commands;

namespace MediCore.Application.Features.Laboratory.Validators
{
    public class DeleteLabResultCommandValidator : AbstractValidator<DeleteLabResultCommand>
    {
        public DeleteLabResultCommandValidator()
        {
            RuleFor(x => x.LabResultId)
                .NotEmpty().WithMessage("Lab result ID is required");
        }
    }
}
