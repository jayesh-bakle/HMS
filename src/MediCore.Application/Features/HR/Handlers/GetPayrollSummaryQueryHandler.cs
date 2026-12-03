using MediatR;
using MediCore.Application.Features.HR.Queries;
using MediCore.Application.Features.HR.DTOs;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class GetPayrollSummaryQueryHandler : IRequestHandler<GetPayrollSummaryQuery, PayrollSummaryResponse>
    {
        private readonly IPayrollService _payrollService;

        public GetPayrollSummaryQueryHandler(IPayrollService payrollService)
        {
            _payrollService = payrollService;
        }

        public async Task<PayrollSummaryResponse> Handle(GetPayrollSummaryQuery request, CancellationToken cancellationToken)
        {
            return await _payrollService.GetPayrollSummaryAsync(request.Month, request.Year);
        }
    }
}
