using FluentValidation;
using MediCore.Application.Features.PatientRegistration.Commands;

namespace MediCore.Application.Features.PatientRegistration.Validators
{
    public class GenerateUHIDCommandValidator : AbstractValidator<GenerateUHIDCommand>
    {
        public GenerateUHIDCommandValidator()
        {
            RuleFor(x => x.HospitalId)
                .NotEmpty().WithMessage("Hospital ID is required");
        }
    }
}
