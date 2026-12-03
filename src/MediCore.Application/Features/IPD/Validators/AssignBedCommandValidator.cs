using FluentValidation;
using MediCore.Application.Features.IPD.Commands;

namespace MediCore.Application.Features.IPD.Validators
{
    public class AssignBedCommandValidator : AbstractValidator<AssignBedCommand>
    {
        public AssignBedCommandValidator()
        {
            RuleFor(x => x.BedId)
                .NotEmpty().WithMessage("Bed ID is required");

            RuleFor(x => x.AdmissionId)
                .NotEmpty().WithMessage("Admission ID is required");
        }
    }
}
