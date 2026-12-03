using FluentValidation;
using MediCore.Application.Features.Laboratory.Commands;

namespace MediCore.Application.Features.Laboratory.Validators
{
    public class DeleteLabSampleCommandValidator : AbstractValidator<DeleteLabSampleCommand>
    {
        public DeleteLabSampleCommandValidator()
        {
            RuleFor(x => x.LabSampleId)
                .NotEmpty().WithMessage("Lab sample ID is required");
        }
    }
}
