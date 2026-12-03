using MediatR;
using MediCore.Application.Features.Billing.Queries;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class GetCollectionReportQueryHandler : IRequestHandler<GetCollectionReportQuery, DailyCollectionReportResponse>
    {
        private readonly ICollectionService _collectionService;

        public GetCollectionReportQueryHandler(ICollectionService collectionService)
        {
            _collectionService = collectionService;
        }

        public async Task<DailyCollectionReportResponse> Handle(GetCollectionReportQuery request, CancellationToken cancellationToken)
        {
            return await _collectionService.GetCollectionReportAsync(request.DateFrom, request.DateTo);
        }
    }
}
