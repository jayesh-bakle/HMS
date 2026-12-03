using FluentValidation;
using MediCore.Application.Features.PatientRegistration.Commands;

namespace MediCore.Application.Features.PatientRegistration.Validators
{
    public class MergePatientRecordsCommandValidator : AbstractValidator<MergePatientRecordsCommand>
    {
        public MergePatientRecordsCommandValidator()
        {
            RuleFor(x => x.SourcePatientId)
                .NotEmpty().WithMessage("Source Patient ID is required");

            RuleFor(x => x.TargetPatientId)
                .NotEmpty().WithMessage("Target Patient ID is required");

            RuleFor(x => x)
                .Must(x => x.SourcePatientId != x.TargetPatientId)
                .WithMessage("Source and Target Patient IDs cannot be the same");
        }
    }
}
