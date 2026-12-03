using FluentValidation;
using MediCore.Application.Features.Clinical.Commands;

namespace MediCore.Application.Features.Clinical.Validators
{
    public class CreateClinicalNoteCommandValidator : AbstractValidator<CreateClinicalNoteCommand>
    {
        public CreateClinicalNoteCommandValidator()
        {
            RuleFor(x => x.PatientId)
                .NotEmpty().WithMessage("Patient ID is required");

            RuleFor(x => x.DoctorId)
                .NotEmpty().WithMessage("Doctor ID is required");

            RuleFor(x => x.AppointmentId)
                .NotEmpty().WithMessage("Appointment ID is required");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(500).WithMessage("Title must not exceed 500 characters");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Content is required");

            RuleFor(x => x.Tags)
                .Must(x => x == null || x.Count <= 20).WithMessage("Maximum 20 tags allowed");
        }
    }
}
