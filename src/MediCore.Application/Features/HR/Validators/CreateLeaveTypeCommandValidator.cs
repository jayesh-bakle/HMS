using FluentValidation;
using MediCore.Application.Features.HR.Commands;

namespace MediCore.Application.Features.HR.Validators
{
    public class CreateLeaveTypeCommandValidator : AbstractValidator<CreateLeaveTypeCommand>
    {
        public CreateLeaveTypeCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Leave type name is required")
                .MaximumLength(100).WithMessage("Leave type name must not exceed 100 characters");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters");

            RuleFor(x => x.MaxDaysPerYear)
                .GreaterThan(0).WithMessage("Max days per year must be greater than 0");
        }
    }
}
