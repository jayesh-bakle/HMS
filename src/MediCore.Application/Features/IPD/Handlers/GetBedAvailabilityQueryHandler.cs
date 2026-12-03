using MediatR;
using MediCore.Application.Features.IPD.Queries;
using MediCore.Application.Features.IPD.DTOs;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class GetBedAvailabilityQueryHandler : IRequestHandler<GetBedAvailabilityQuery, BedListResponse>
    {
        private readonly IBedService _bedService;

        public GetBedAvailabilityQueryHandler(IBedService bedService)
        {
            _bedService = bedService;
        }

        public async Task<BedListResponse> Handle(GetBedAvailabilityQuery request, CancellationToken cancellationToken)
        {
            return await _bedService.GetBedAvailabilityAsync(request.WardId, request.BedType, request.BedStatus);
        }
    }
}
