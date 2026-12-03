using MediatR;
using MediCore.Application.Features.Billing.Queries;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class GetOutstandingReportQueryHandler : IRequestHandler<GetOutstandingReportQuery, OutstandingReportResponse>
    {
        private readonly ICollectionService _collectionService;

        public GetOutstandingReportQueryHandler(ICollectionService collectionService)
        {
            _collectionService = collectionService;
        }

        public async Task<OutstandingReportResponse> Handle(GetOutstandingReportQuery request, CancellationToken cancellationToken)
        {
            return await _collectionService.GetOutstandingReportAsync(request.DateFrom, request.DateTo, request.Status, request.PageNumber, request.PageSize);
        }
    }
}
