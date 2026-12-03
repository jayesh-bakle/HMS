using FluentValidation;
using MediCore.Application.Features.HR.Commands;

namespace MediCore.Application.Features.HR.Validators
{
    public class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
    {
        public UpdateEmployeeCommandValidator()
        {
            RuleFor(x => x.EmployeeId)
                .NotEmpty().WithMessage("Employee ID is required");

            RuleFor(x => x.FirstName)
                .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.FirstName))
                .WithMessage("First name must not exceed 100 characters");

            RuleFor(x => x.LastName)
                .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.LastName))
                .WithMessage("Last name must not exceed 100 characters");

            RuleFor(x => x.Email)
                .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
                .WithMessage("Invalid email format");

            RuleFor(x => x.Phone)
                .Matches(@"^[\+]?[0-9\s\-\(\)]{10,15}$").When(x => !string.IsNullOrEmpty(x.Phone))
                .WithMessage("Invalid phone number format");

            RuleFor(x => x.JoiningDate)
                .LessThanOrEqualTo(DateTime.Today).When(x => x.JoiningDate.HasValue)
                .WithMessage("Joining date cannot be in the future");

            RuleFor(x => x.Salary)
                .GreaterThan(0).When(x => x.Salary.HasValue)
                .WithMessage("Salary must be greater than 0");

            RuleFor(x => x.BankIFSC)
                .Matches(@"^[A-Z]{4}0[A-Z0-9]{6}$").When(x => !string.IsNullOrEmpty(x.BankIFSC))
                .WithMessage("Invalid IFSC code format");
        }
    }
}
