using MediatR;
using MediCore.Application.Features.IPD.Queries;
using MediCore.Application.Features.IPD.DTOs;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class GetWardListQueryHandler : IRequestHandler<GetWardListQuery, WardListResponse>
    {
        private readonly IWardService _wardService;

        public GetWardListQueryHandler(IWardService wardService)
        {
            _wardService = wardService;
        }

        public async Task<WardListResponse> Handle(GetWardListQuery request, CancellationToken cancellationToken)
        {
            return await _wardService.GetWardListAsync(request);
        }
    }
}
