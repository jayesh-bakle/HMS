using FluentValidation;
using MediCore.Application.Features.Clinical.Commands;

namespace MediCore.Application.Features.Clinical.Validators
{
    public class CreatePrescriptionCommandValidator : AbstractValidator<CreatePrescriptionCommand>
    {
        public CreatePrescriptionCommandValidator()
        {
            RuleFor(x => x.PatientId)
                .NotEmpty().WithMessage("Patient ID is required");

            RuleFor(x => x.DoctorId)
                .NotEmpty().WithMessage("Doctor ID is required");

            RuleFor(x => x.AppointmentId)
                .NotEmpty().WithMessage("Appointment ID is required");

            RuleFor(x => x.PrescriptionDate)
                .NotEmpty().WithMessage("Prescription date is required")
                .LessThanOrEqualTo(DateTime.Today.AddDays(30)).WithMessage("Prescription date cannot be more than 30 days in the future");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters");

            RuleFor(x => x.Items)
                .NotEmpty().WithMessage("At least one prescription item is required")
                .Must(x => x.Count <= 20).WithMessage("Maximum 20 items per prescription");

            RuleForEach(x => x.Items).SetValidator(new PrescriptionItemRequestValidator());
        }
    }

    public class PrescriptionItemRequestValidator : AbstractValidator<PrescriptionItemRequest>
    {
        public PrescriptionItemRequestValidator()
        {
            RuleFor(x => x.MedicineId)
                .NotEmpty().WithMessage("Medicine ID is required");

            RuleFor(x => x.Dosage)
                .NotEmpty().WithMessage("Dosage is required")
                .MaximumLength(100).WithMessage("Dosage must not exceed 100 characters");

            RuleFor(x => x.Frequency)
                .NotEmpty().WithMessage("Frequency is required")
                .MaximumLength(100).WithMessage("Frequency must not exceed 100 characters");

            RuleFor(x => x.Duration)
                .NotEmpty().WithMessage("Duration is required")
                .MaximumLength(100).WithMessage("Duration must not exceed 100 characters");

            RuleFor(x => x.Instructions)
                .MaximumLength(500).WithMessage("Instructions must not exceed 500 characters");
        }
    }
}
