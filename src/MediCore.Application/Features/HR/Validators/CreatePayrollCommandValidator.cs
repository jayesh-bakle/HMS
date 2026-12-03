using FluentValidation;
using MediCore.Application.Features.HR.Commands;

namespace MediCore.Application.Features.HR.Validators
{
    public class CreatePayrollCommandValidator : AbstractValidator<CreatePayrollCommand>
    {
        public CreatePayrollCommandValidator()
        {
            RuleFor(x => x.EmployeeId)
                .NotEmpty().WithMessage("Employee ID is required");

            RuleFor(x => x.Month)
                .InclusiveBetween(1, 12).WithMessage("Month must be between 1 and 12");

            RuleFor(x => x.Year)
                .InclusiveBetween(2000, 2100).WithMessage("Year must be between 2000 and 2100");

            RuleFor(x => x.BasicSalary)
                .GreaterThanOrEqualTo(0).WithMessage("Basic salary must be greater than or equal to 0");

            RuleFor(x => x.HRA)
                .GreaterThanOrEqualTo(0).WithMessage("HRA must be greater than or equal to 0");

            RuleFor(x => x.DA)
                .GreaterThanOrEqualTo(0).WithMessage("DA must be greater than or equal to 0");

            RuleFor(x => x.TA)
                .GreaterThanOrEqualTo(0).WithMessage("TA must be greater than or equal to 0");

            RuleFor(x => x.MA)
                .GreaterThanOrEqualTo(0).WithMessage("MA must be greater than or equal to 0");

            RuleFor(x => x.OtherAllowances)
                .GreaterThanOrEqualTo(0).WithMessage("Other allowances must be greater than or equal to 0");

            RuleFor(x => x.GrossSalary)
                .GreaterThanOrEqualTo(0).WithMessage("Gross salary must be greater than or equal to 0");

            RuleFor(x => x.PF)
                .GreaterThanOrEqualTo(0).WithMessage("PF must be greater than or equal to 0");

            RuleFor(x => x.ESI)
                .GreaterThanOrEqualTo(0).WithMessage("ESI must be greater than or equal to 0");

            RuleFor(x => x.PT)
                .GreaterThanOrEqualTo(0).WithMessage("PT must be greater than or equal to 0");

            RuleFor(x => x.TDS)
                .GreaterThanOrEqualTo(0).WithMessage("TDS must be greater than or equal to 0");

            RuleFor(x => x.TotalDeductions)
                .GreaterThanOrEqualTo(0).WithMessage("Total deductions must be greater than or equal to 0");

            RuleFor(x => x.NetSalary)
                .GreaterThanOrEqualTo(0).WithMessage("Net salary must be greater than or equal to 0");
        }
    }
}
