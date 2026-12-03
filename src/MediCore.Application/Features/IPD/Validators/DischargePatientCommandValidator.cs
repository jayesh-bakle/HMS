using FluentValidation;
using MediCore.Application.Features.IPD.Commands;

namespace MediCore.Application.Features.IPD.Validators
{
    public class DischargePatientCommandValidator : AbstractValidator<DischargePatientCommand>
    {
        public DischargePatientCommandValidator()
        {
            RuleFor(x => x.AdmissionId)
                .NotEmpty().WithMessage("Admission ID is required");

            RuleFor(x => x.DischargeDate)
                .NotEmpty().WithMessage("Discharge date is required")
                .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Discharge date cannot be in the future");

            RuleFor(x => x.DischargeType)
                .NotEmpty().WithMessage("Discharge type is required")
                .Must(x => new[] { "Normal", "Transfer", "Death", "LAMA", "Referral" }.Contains(x))
                .WithMessage("Invalid discharge type");

            RuleFor(x => x.DischargeSummary)
                .NotEmpty().WithMessage("Discharge summary is required")
                .MaximumLength(2000).WithMessage("Discharge summary must not exceed 2000 characters");

            RuleFor(x => x.DischargeInstructions)
                .MaximumLength(1000).WithMessage("Discharge instructions must not exceed 1000 characters");

            RuleFor(x => x.DischargeCondition)
                .Must(x => new[] { "Stable", "Improved", "Critical", "Death" }.Contains(x))
                .WithMessage("Invalid discharge condition");
        }
    }
}
