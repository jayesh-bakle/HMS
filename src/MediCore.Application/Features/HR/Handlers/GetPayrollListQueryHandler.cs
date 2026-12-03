using MediatR;
using MediCore.Application.Features.HR.Queries;
using MediCore.Application.Features.HR.DTOs;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class GetPayrollListQueryHandler : IRequestHandler<GetPayrollListQuery, PayrollListResponse>
    {
        private readonly IPayrollService _payrollService;

        public GetPayrollListQueryHandler(IPayrollService payrollService)
        {
            _payrollService = payrollService;
        }

        public async Task<PayrollListResponse> Handle(GetPayrollListQuery request, CancellationToken cancellationToken)
        {
            return await _payrollService.GetPayrollListAsync(request);
        }
    }
}
