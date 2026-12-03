using MediatR;
using MediCore.Application.Features.Billing.Queries;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class GetDailyCollectionReportQueryHandler : IRequestHandler<GetDailyCollectionReportQuery, DailyCollectionReportResponse>
    {
        private readonly ICollectionService _collectionService;

        public GetDailyCollectionReportQueryHandler(ICollectionService collectionService)
        {
            _collectionService = collectionService;
        }

        public async Task<DailyCollectionReportResponse> Handle(GetDailyCollectionReportQuery request, CancellationToken cancellationToken)
        {
            return await _collectionService.GetDailyCollectionReportAsync(request.ReportDate);
        }
    }
}
