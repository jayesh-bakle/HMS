using MediatR;
using MediCore.Application.Features.HR.Queries;
using MediCore.Application.Features.HR.DTOs;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class GetPayslipQueryHandler : IRequestHandler<GetPayslipQuery, PayslipResponse>
    {
        private readonly IPayrollService _payrollService;

        public GetPayslipQueryHandler(IPayrollService payrollService)
        {
            _payrollService = payrollService;
        }

        public async Task<PayslipResponse> Handle(GetPayslipQuery request, CancellationToken cancellationToken)
        {
            return await _payrollService.GetPayslipAsync(request.PayrollId);
        }
    }
}
