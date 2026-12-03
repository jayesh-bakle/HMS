using MediatR;
using MediCore.Application.Features.HR.Commands;
using MediCore.Application.Features.HR.DTOs;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class UpdatePayrollCommandHandler : IRequestHandler<UpdatePayrollCommand, bool>
    {
        private readonly IPayrollService _payrollService;

        public UpdatePayrollCommandHandler(IPayrollService payrollService)
        {
            _payrollService = payrollService;
        }

        public async Task<bool> Handle(UpdatePayrollCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new UpdatePayrollRequest
            {
                PayrollId = request.PayrollId,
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

            return await _payrollService.UpdatePayrollAsync(requestDto);
        }
    }
}
