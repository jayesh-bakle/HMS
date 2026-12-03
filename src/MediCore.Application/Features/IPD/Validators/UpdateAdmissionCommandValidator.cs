using FluentValidation;
using MediCore.Application.Features.IPD.Commands;

namespace MediCore.Application.Features.IPD.Validators
{
    public class UpdateAdmissionCommandValidator : AbstractValidator<UpdateAdmissionCommand>
    {
        public UpdateAdmissionCommandValidator()
        {
            RuleFor(x => x.AdmissionId)
                .NotEmpty().WithMessage("Admission ID is required");

            RuleFor(x => x.WardId)
                .Must(x => string.IsNullOrEmpty(x) || !string.IsNullOrEmpty(x))
                .WithMessage("Ward ID is invalid");

            RuleFor(x => x.DoctorId)
                .Must(x => string.IsNullOrEmpty(x) || !string.IsNullOrEmpty(x))
                .WithMessage("Doctor ID is invalid");

            RuleFor(x => x.DischargeDate)
                .GreaterThanOrEqualTo(DateTime.Today).When(x => x.DischargeDate.HasValue)
                .WithMessage("Discharge date cannot be in the past");

            RuleFor(x => x.Status)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Admitted", "Discharged", "Transferred" }.Contains(x))
                .WithMessage("Invalid admission status");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters");
        }
    }
}
