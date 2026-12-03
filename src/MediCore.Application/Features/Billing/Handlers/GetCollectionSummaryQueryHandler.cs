using MediatR;
using MediCore.Application.Features.Billing.Queries;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class GetCollectionSummaryQueryHandler : IRequestHandler<GetCollectionSummaryQuery, CollectionSummaryResponse>
    {
        private readonly ICollectionService _collectionService;

        public GetCollectionSummaryQueryHandler(ICollectionService collectionService)
        {
            _collectionService = collectionService;
        }

        public async Task<CollectionSummaryResponse> Handle(GetCollectionSummaryQuery request, CancellationToken cancellationToken)
        {
            return await _collectionService.GetCollectionSummaryAsync(request.DateFrom, request.DateTo);
        }
    }
}
