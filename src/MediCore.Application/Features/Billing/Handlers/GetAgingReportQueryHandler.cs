using MediatR;
using MediCore.Application.Features.Billing.Queries;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class GetAgingReportQueryHandler : IRequestHandler<GetAgingReportQuery, AgingReportResponse>
    {
        private readonly ICollectionService _collectionService;

        public GetAgingReportQueryHandler(ICollectionService collectionService)
        {
            _collectionService = collectionService;
        }

        public async Task<AgingReportResponse> Handle(GetAgingReportQuery request, CancellationToken cancellationToken)
        {
            return await _collectionService.GetAgingReportAsync(request.AsOfDate);
        }
    }
}
