using FluentValidation;
using MediCore.Application.Features.PatientRegistration.Commands;

namespace MediCore.Application.Features.PatientRegistration.Validators
{
    public class DeletePatientCommandValidator : AbstractValidator<DeletePatientCommand>
    {
        public DeletePatientCommandValidator()
        {
            RuleFor(x => x.PatientId)
                .NotEmpty().WithMessage("Patient ID is required");
        }
    }
}
