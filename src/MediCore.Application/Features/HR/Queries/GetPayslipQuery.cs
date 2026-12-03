using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Queries
{
    public class GetPayslipQuery : IRequest<PayslipResponse>
    {
        public string PayrollId { get; set; } = string.Empty.
    }
}
