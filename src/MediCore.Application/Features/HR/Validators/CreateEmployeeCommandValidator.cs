using FluentValidation;
using MediCore.Application.Features.HR.Commands;

namespace MediCore.Application.Features.HR.Validators
{
    public class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommand>
    {
        public CreateEmployeeCommandValidator()
        {
            RuleFor(x => x.EmployeeCode)
                .NotEmpty().WithMessage("Employee code is required")
                .MaximumLength(50).WithMessage("Employee code must not exceed 50 characters");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required")
                .MaximumLength(100).WithMessage("First name must not exceed 100 characters");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required")
                .MaximumLength(100).WithMessage("Last name must not exceed 100 characters");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(x => x.Phone)
                .Matches(@"^[\+]?[0-9\s\-\(\)]{10,15}$").When(x => !string.IsNullOrEmpty(x.Phone))
                .WithMessage("Invalid phone number format");

            RuleFor(x => x.DepartmentId)
                .NotEmpty().WithMessage("Department ID is required");

            RuleFor(x => x.Designation)
                .NotEmpty().WithMessage("Designation is required")
                .MaximumLength(100).WithMessage("Designation must not exceed 100 characters");

            RuleFor(x => x.JoiningDate)
                .NotEmpty().WithMessage("Joining date is required")
                .LessThanOrEqualTo(DateTime.Today).WithMessage("Joining date cannot be in the future");

            RuleFor(x => x.Salary)
                .GreaterThan(0).WithMessage("Salary must be greater than 0");

            RuleFor(x => x.BankAccountNumber)
                .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.BankAccountNumber))
                .WithMessage("Bank account number must not exceed 100 characters");

            RuleFor(x => x.BankIFSC)
                .Matches(@"^[A-Z]{4}0[A-Z0-9]{6}$").When(x => !string.IsNullOrEmpty(x.BankIFSC))
                .WithMessage("Invalid IFSC code format");

            RuleFor(x => x.PAN)
                .Matches(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$").When(x => !string.IsNullOrEmpty(x.PAN))
                .WithMessage("Invalid PAN format");

            RuleFor(x => x.Aadhaar)
                .Matches(@"^\d{12}$").When(x => !string.IsNullOrEmpty(x.Aadhaar))
                .WithMessage("Aadhaar must be 12 digits");

            RuleFor(x => x.Address)
                .MaximumLength(500).When(x => !string.IsNullOrEmpty(x.Address))
                .WithMessage("Address must not exceed 500 characters");
        }
    }
}
