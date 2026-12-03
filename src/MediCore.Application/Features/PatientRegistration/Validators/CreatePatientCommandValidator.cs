using FluentValidation;
using MediCore.Application.Features.PatientRegistration.Commands;

namespace MediCore.Application.Features.PatientRegistration.Validators
{
    public class CreatePatientCommandValidator : AbstractValidator<CreatePatientCommand>
    {
        public CreatePatientCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required")
                .MaximumLength(100).WithMessage("First name must not exceed 100 characters");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required")
                .MaximumLength(100).WithMessage("Last name must not exceed 100 characters");

            RuleFor(x => x.MiddleName)
                .MaximumLength(100).WithMessage("Middle name must not exceed 100 characters");

            RuleFor(x => x.DateOfBirth)
                .NotEmpty().WithMessage("Date of birth is required")
                .LessThanOrEqualTo(DateTime.Today).WithMessage("Date of birth cannot be in the future")
                .GreaterThan(DateTime.Today.AddYears(-150)).WithMessage("Date of birth is not valid");

            RuleFor(x => x.Gender)
                .NotEmpty().WithMessage("Gender is required")
                .Must(x => new[] { "Male", "Female", "Other" }.Contains(x))
                .WithMessage("Gender must be Male, Female, or Other");

            RuleFor(x => x.BloodGroup)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" }.Contains(x))
                .WithMessage("Invalid blood group");

            RuleFor(x => x.MaritalStatus)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Single", "Married", "Divorced", "Widowed" }.Contains(x))
                .WithMessage("Invalid marital status");

            RuleFor(x => x.Nationality)
                .MaximumLength(50).WithMessage("Nationality must not exceed 50 characters");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required")
                .MaximumLength(500).WithMessage("Address must not exceed 500 characters");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required")
                .Matches(@"^[\+]?[0-9\s\-\(\)]{10,15}$").WithMessage("Invalid phone number format");

            RuleFor(x => x.Email)
                .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
                .WithMessage("Invalid email format");

            RuleFor(x => x.EmergencyContactName)
                .MaximumLength(100).WithMessage("Emergency contact name must not exceed 100 characters");

            RuleFor(x => x.EmergencyContactPhone)
                .Matches(@"^[\+]?[0-9\s\-\(\)]{10,15}$").When(x => !string.IsNullOrEmpty(x.EmergencyContactPhone))
                .WithMessage("Invalid emergency contact phone format");

            RuleFor(x => x.EmergencyContactRelation)
                .MaximumLength(50).WithMessage("Emergency contact relation must not exceed 50 characters");

            RuleFor(x => x.AbhaId)
                .Matches(@"^\d{14}$").When(x => !string.IsNullOrEmpty(x.AbhaId))
                .WithMessage("ABHA ID must be 14 digits");
        }
    }
}
