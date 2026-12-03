using FluentValidation;
using MediCore.Application.Features.IPD.Commands;

namespace MediCore.Application.Features.IPD.Validators
{
    public class ReleaseBedCommandValidator : AbstractValidator<ReleaseBedCommand>
    {
        public ReleaseBedCommandValidator()
        {
            RuleFor(x => x.BedId)
                .NotEmpty().WithMessage("Bed ID is required");
        }
    }
}
