using MediatR;
using MediCore.Application.Features.IPD.Queries;
using MediCore.Application.Features.IPD.DTOs;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class GetBedByIdQueryHandler : IRequestHandler<GetBedByIdQuery, BedResponse>
    {
        private readonly IBedService _bedService;

        public GetBedByIdQueryHandler(IBedService bedService)
        {
            _bedService = bedService;
        }

        public async Task<BedResponse> Handle(GetBedByIdQuery request, CancellationToken cancellationToken)
        {
            return await _bedService.GetBedByIdAsync(request.BedId);
        }
    }
}
