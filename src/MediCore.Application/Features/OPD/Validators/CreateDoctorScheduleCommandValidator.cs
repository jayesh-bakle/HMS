using FluentValidation;
using MediCore.Application.Features.OPD.Commands;

namespace MediCore.Application.Features.OPD.Validators
{
    public class CreateDoctorScheduleCommandValidator : AbstractValidator<CreateDoctorScheduleCommand>
    {
        public CreateDoctorScheduleCommandValidator()
        {
            RuleFor(x => x.DoctorId)
                .NotEmpty().WithMessage("Doctor ID is required");

            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("Schedule date is required")
                .GreaterThanOrEqualTo(DateTime.Today).WithMessage("Schedule date cannot be in the past");

            RuleFor(x => x.StartTime)
                .NotEmpty().WithMessage("Start time is required")
                .LessThan(x => x.EndTime).WithMessage("Start time must be before end time");

            RuleFor(x => x.EndTime)
                .NotEmpty().WithMessage("End time is required")
                .GreaterThan(x => x.StartTime).WithMessage("End time must be after start time");

            RuleFor(x => x.SlotDuration)
                .InclusiveBetween(5, 60).WithMessage("Slot duration must be between 5 and 60 minutes")
                .Must(x => x % 5 == 0).WithMessage("Slot duration must be a multiple of 5 minutes");
        }
    }
}
