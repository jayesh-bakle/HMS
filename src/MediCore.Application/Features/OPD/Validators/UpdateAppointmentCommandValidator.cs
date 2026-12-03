using FluentValidation;
using MediCore.Application.Features.OPD.Commands;

namespace MediCore.Application.Features.OPD.Validators
{
    public class UpdateAppointmentCommandValidator : AbstractValidator<UpdateAppointmentCommand>
    {
        public UpdateAppointmentCommandValidator()
        {
            RuleFor(x => x.AppointmentId)
                .NotEmpty().WithMessage("Appointment ID is required");

            RuleFor(x => x.AppointmentDate)
                .GreaterThanOrEqualTo(DateTime.Today).When(x => x.AppointmentDate.HasValue)
                .WithMessage("Appointment date cannot be in the past");

            RuleFor(x => x.Status)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Scheduled", "Confirmed", "Completed", "Cancelled", "NoShow" }.Contains(x))
                .WithMessage("Invalid appointment status");

            RuleFor(x => x.Priority)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Normal", "Urgent", "Emergency" }.Contains(x))
                .WithMessage("Invalid priority level");

            RuleFor(x => x.Reason)
                .MaximumLength(500).WithMessage("Reason must not exceed 500 characters");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters");
        }
    }
}
