using MediatR;
using MediCore.Application.Features.IPD.Queries;
using MediCore.Application.Features.IPD.DTOs;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class GetBedListQueryHandler : IRequestHandler<GetBedListQuery, BedListResponse>
    {
        private readonly IBedService _bedService;

        public GetBedListQueryHandler(IBedService bedService)
        {
            _bedService = bedService;
        }

        public async Task<BedListResponse> Handle(GetBedListQuery request, CancellationToken cancellationToken)
        {
            return await _bedService.GetBedListAsync(request);
        }
    }
}
