using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Queries
{
    public class GetPayrollSummaryQuery : IRequest<PayrollSummaryResponse>
    {
        public int Month { get; set; }
        public int Year { get; set; }
    }
}
