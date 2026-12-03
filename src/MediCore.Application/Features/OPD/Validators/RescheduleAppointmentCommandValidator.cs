using FluentValidation;
using MediCore.Application.Features.OPD.Commands;

namespace MediCore.Application.Features.OPD.Validators
{
    public class RescheduleAppointmentCommandValidator : AbstractValidator<RescheduleAppointmentCommand>
    {
        public RescheduleAppointmentCommandValidator()
        {
            RuleFor(x => x.AppointmentId)
                .NotEmpty().WithMessage("Appointment ID is required");

            RuleFor(x => x.NewAppointmentDate)
                .NotEmpty().WithMessage("New appointment date is required")
                .GreaterThanOrEqualTo(DateTime.Today).WithMessage("New appointment date cannot be in the past");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("Reschedule reason is required")
                .MaximumLength(500).WithMessage("Reason must not exceed 500 characters");
        }
    }
}
