using MediatR;
using MediCore.Application.Features.HR.Commands;
using MediCore.Application.Features.HR.DTOs;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class GeneratePayslipCommandHandler : IRequestHandler<GeneratePayslipCommand, PayslipResponse>
    {
        private readonly IPayrollService _payrollService;

        public GeneratePayslipCommandHandler(IPayrollService payrollService)
        {
            _payrollService = payrollService;
        }

        public async Task<PayslipResponse> Handle(GeneratePayslipCommand request, CancellationToken cancellationToken)
        {
            return await _payrollService.GeneratePayslipAsync(request.PayrollId);
        }
    }
}
