using MediatR;
using MediCore.Application.Features.Billing.DTOs;

namespace MediCore.Application.Features.Billing.Queries
{
    public class GetAgingReportQuery : IRequest<AgingReportResponse>
    {
        public DateTime AsOfDate { get; set; }
    }
}
