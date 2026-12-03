using FluentValidation;
using MediCore.Application.Features.HR.Commands;

namespace MediCore.Application.Features.HR.Validators
{
    public class UpdateAttendanceCommandValidator : AbstractValidator<UpdateAttendanceCommand>
    {
        public UpdateAttendanceCommandValidator()
        {
            RuleFor(x => x.AttendanceId)
                .NotEmpty().WithMessage("Attendance ID is required");

            RuleFor(x => x.CheckInTime)
                .LessThan(x => x.CheckOutTime).When(x => x.CheckInTime.HasValue && x.CheckOutTime.HasValue)
                .WithMessage("Check-in time must be before check-out time");

            RuleFor(x => x.Status)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Present", "Absent", "Late", "HalfDay", "OnLeave" }.Contains(x))
                .WithMessage("Invalid attendance status");
        }
    }
}
