using FluentValidation;
using MediCore.Application.Features.OPD.Commands;

namespace MediCore.Application.Features.OPD.Validators
{
    public class UnblockTimeSlotCommandValidator : AbstractValidator<UnblockTimeSlotCommand>
    {
        public UnblockTimeSlotCommandValidator()
        {
            RuleFor(x => x.ScheduleId)
                .NotEmpty().WithMessage("Schedule ID is required");

            RuleFor(x => x.StartTime)
                .NotEmpty().WithMessage("Start time is required");

            RuleFor(x => x.EndTime)
                .NotEmpty().WithMessage("End time is required")
                .GreaterThan(x => x.StartTime).WithMessage("End time must be after start time");
        }
    }
}
