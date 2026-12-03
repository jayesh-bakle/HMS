using MediatR;
using MediCore.Application.Features.OPD.Queries;
using MediCore.Application.Features.OPD.DTOs;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class GetQueueTokensQueryHandler : IRequestHandler<GetQueueTokensQuery, QueueTokenListResponse>
    {
        private readonly ITokenService _tokenService;

        public GetQueueTokensQueryHandler(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        public async Task<QueueTokenListResponse> Handle(GetQueueTokensQuery request, CancellationToken cancellationToken)
        {
            return await _tokenService.GetQueueTokensAsync(request.DoctorId, request.TokenDate, request.Status);
        }
    }
}
