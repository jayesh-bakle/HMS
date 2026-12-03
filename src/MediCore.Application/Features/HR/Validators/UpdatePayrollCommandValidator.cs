using FluentValidation;
using MediCore.Application.Features.HR.Commands;

namespace MediCore.Application.Features.HR.Validators
{
    public class UpdatePayrollCommandValidator : AbstractValidator<UpdatePayrollCommand>
    {
        public UpdatePayrollCommandValidator()
        {
            RuleFor(x => x.PayrollId)
                .NotEmpty().WithMessage("Payroll ID is required");

            RuleFor(x => x.BasicSalary)
                .GreaterThanOrEqualTo(0).When(x => x.BasicSalary.HasValue)
                .WithMessage("Basic salary must be greater than or equal to 0");

            RuleFor(x => x.HRA)
                .GreaterThanOrEqualTo(0).When(x => x.HRA.HasValue)
                .WithMessage("HRA must be greater than or equal to 0");

            RuleFor(x => x.DA)
                .GreaterThanOrEqualTo(0).When(x => x.DA.HasValue)
                .WithMessage("DA must be greater than or equal to 0");

            RuleFor(x => x.TA)
                .GreaterThanOrEqualTo(0).When(x => x.TA.HasValue)
                .WithMessage("TA must be greater than or equal to 0");

            RuleFor(x => x.MA)
                .GreaterThanOrEqualTo(0).When(x => x.MA.HasValue)
                .WithMessage("MA must be greater than or equal to 0");

            RuleFor(x => x.GrossSalary)
                .GreaterThanOrEqualTo(0).When(x => x.GrossSalary.HasValue)
                .WithMessage("Gross salary must be greater than or equal to 0");

            RuleFor(x => x.PF)
                .GreaterThanOrEqualTo(0).When(x => x.PF.HasValue)
                .WithMessage("PF must be greater than or equal to 0");

            RuleFor(x => x.ESI)
                .GreaterThanOrEqualTo(0).When(x => x.ESI.HasValue)
                .WithMessage("ESI must be greater than or equal to 0");
        }
    }
}
