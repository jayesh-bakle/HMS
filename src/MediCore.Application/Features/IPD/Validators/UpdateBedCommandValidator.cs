using FluentValidation;
using MediCore.Application.Features.IPD.Commands;

namespace MediCore.Application.Features.IPD.Validators
{
    public class UpdateBedCommandValidator : AbstractValidator<UpdateBedCommand>
    {
        public UpdateBedCommandValidator()
        {
            RuleFor(x => x.BedId)
                .NotEmpty().WithMessage("Bed ID is required");

            RuleFor(x => x.BedNumber)
                .MaximumLength(20).When(x => !string.IsNullOrEmpty(x.BedNumber))
                .WithMessage("Bed number must not exceed 20 characters");

            RuleFor(x => x.BedType)
                .MaximumLength(50).When(x => !string.IsNullOrEmpty(x.BedType))
                .WithMessage("Bed type must not exceed 50 characters");

            RuleFor(x => x.BedStatus)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Available", "Occupied", "Reserved", "Maintenance", "Closed" }.Contains(x))
                .WithMessage("Invalid bed status");
        }
    }
}
