using MediatR;
using MediCore.Application.Features.IPD.Queries;
using MediCore.Application.Features.IPD.DTOs;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class GetWardByIdQueryHandler : IRequestHandler<GetWardByIdQuery, WardResponse>
    {
        private readonly IWardService _wardService;

        public GetWardByIdQueryHandler(IWardService wardService)
        {
            _wardService = wardService;
        }

        public async Task<WardResponse> Handle(GetWardByIdQuery request, CancellationToken cancellationToken)
        {
            return await _wardService.GetWardByIdAsync(request.WardId);
        }
    }
}
