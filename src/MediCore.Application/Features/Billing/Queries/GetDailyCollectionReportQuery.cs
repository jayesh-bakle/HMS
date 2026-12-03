using MediatR;
using MediCore.Application.Features.Billing.DTOs;

namespace MediCore.Application.Features.Billing.Queries
{
    public class GetDailyCollectionReportQuery : IRequest<DailyCollectionReportResponse>
    {
        public DateTime ReportDate { get; set; }
    }
}
