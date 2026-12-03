using MediatR;
using MediCore.Application.Features.HR.Commands;
using MediCore.Application.Features.HR.DTOs;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class CreatePayrollCommandHandler : IRequestHandler<CreatePayrollCommand, string>
    {
        private readonly IPayrollService _payrollService;

        public CreatePayrollCommandHandler(IPayrollService payrollService)
        {
            _payrollService = payrollService;
        }

        public async Task<string> Handle(CreatePayrollCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreatePayrollRequest
            {
                EmployeeId = request.EmployeeId,
                Month = request.Month,
                Year = request.Year,
                BasicSalary = request.BasicSalary,
                HRA = request.HRA,
                DA = request.DA,
                TA = request.TA,
                MA = request.MA,
                OtherAllowances = request.OtherAllowances,
                GrossSalary = request.GrossSalary,
                PF = request.PF,
                ESI = request.ESI,
                PT = request.PT,
                TDS = request.TDS,
                OtherDeductions = request.OtherDeductions,
                TotalDeductions = request.TotalDeductions,
                NetSalary = request.NetSalary
            };

            return await _payrollService.CreatePayrollAsync(requestDto);
        }
    }
}
