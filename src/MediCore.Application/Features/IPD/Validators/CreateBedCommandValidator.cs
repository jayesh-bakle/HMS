using FluentValidation;
using MediCore.Application.Features.IPD.Commands;

namespace MediCore.Application.Features.IPD.Validators
{
    public class CreateBedCommandValidator : AbstractValidator<CreateBedCommand>
    {
        public CreateBedCommandValidator()
        {
            RuleFor(x => x.WardId)
                .NotEmpty().WithMessage("Ward ID is required");

            RuleFor(x => x.BedNumber)
                .NotEmpty().WithMessage("Bed number is required")
                .MaximumLength(20).WithMessage("Bed number must not exceed 20 characters");

            RuleFor(x => x.BedType)
                .NotEmpty().WithMessage("Bed type is required")
                .MaximumLength(50).WithMessage("Bed type must not exceed 50 characters");

            RuleFor(x => x.BedStatus)
                .Must(x => new[] { "Available", "Occupied", "Reserved", "Maintenance", "Closed" }.Contains(x))
                .WithMessage("Invalid bed status");
        }
    }
}
