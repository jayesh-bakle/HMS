using FluentValidation;
using MediCore.Application.Features.HR.Commands;

namespace MediCore.Application.Features.HR.Validators
{
    public class RecordAttendanceCommandValidator : AbstractValidator<RecordAttendanceCommand>
    {
        public RecordAttendanceCommandValidator()
        {
            RuleFor(x => x.EmployeeId)
                .NotEmpty().WithMessage("Employee ID is required");

            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("Date is required")
                .LessThanOrEqualTo(DateTime.Today).WithMessage("Attendance date cannot be in the future");

            RuleFor(x => x.CheckInTime)
                .LessThan(x => x.CheckOutTime).When(x => x.CheckInTime.HasValue && x.CheckOutTime.HasValue)
                .WithMessage("Check-in time must be before check-out time");

            RuleFor(x => x.Status)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Present", "Absent", "Late", "HalfDay", "OnLeave" }.Contains(x))
                .WithMessage("Invalid attendance status");
        }
    }
}
