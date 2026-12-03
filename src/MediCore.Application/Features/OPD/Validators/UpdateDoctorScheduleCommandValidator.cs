using FluentValidation;
using MediCore.Application.Features.OPD.Commands;

namespace MediCore.Application.Features.OPD.Validators
{
    public class UpdateDoctorScheduleCommandValidator : AbstractValidator<UpdateDoctorScheduleCommand>
    {
        public UpdateDoctorScheduleCommandValidator()
        {
            RuleFor(x => x.ScheduleId)
                .NotEmpty().WithMessage("Schedule ID is required");

            RuleFor(x => x.StartTime)
                .LessThan(x => x.EndTime).When(x => x.StartTime.HasValue && x.EndTime.HasValue)
                .WithMessage("Start time must be before end time");

            RuleFor(x => x.SlotDuration)
                .InclusiveBetween(5, 60).When(x => x.SlotDuration.HasValue)
                .WithMessage("Slot duration must be between 5 and 60 minutes")
                .Must(x => x % 5 == 0).When(x => x.SlotDuration.HasValue)
                .WithMessage("Slot duration must be a multiple of 5 minutes");
        }
    }
}
