using FluentValidation;
using MediCore.Application.Features.OPD.Commands;

namespace MediCore.Application.Features.OPD.Validators
{
    public class BlockTimeSlotCommandValidator : AbstractValidator<BlockTimeSlotCommand>
    {
        public BlockTimeSlotCommandValidator()
        {
            RuleFor(x => x.ScheduleId)
                .NotEmpty().WithMessage("Schedule ID is required");

            RuleFor(x => x.StartTime)
                .NotEmpty().WithMessage("Start time is required")
                .LessThan(x => x.EndTime).WithMessage("Start time must be before end time");

            RuleFor(x => x.EndTime)
                .NotEmpty().WithMessage("End time is required")
                .GreaterThan(x => x.StartTime).WithMessage("End time must be after start time");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("Block reason is required")
                .MaximumLength(500).WithMessage("Reason must not exceed 500 characters");
        }
    }
}
