using MediatR;
using MediCore.Application.Features.HR.Queries;
using MediCore.Application.Features.HR.DTOs;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class GetPayrollByIdQueryHandler : IRequestHandler<GetPayrollByIdQuery, PayrollResponse>
    {
        private readonly IPayrollService _payrollService;

        public GetPayrollByIdQueryHandler(IPayrollService payrollService)
        {
            _payrollService = payrollService;
        }

        public async Task<PayrollResponse> Handle(GetPayrollByIdQuery request, CancellationToken cancellationToken)
        {
            return await _payrollService.GetPayrollByIdAsync(request.PayrollId);
        }
    }
}
