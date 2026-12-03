using MediatR;
using MediCore.Application.Features.OPD.Queries;
using MediCore.Application.Features.OPD.DTOs;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class GetQueueStatisticsQueryHandler : IRequestHandler<GetQueueStatisticsQuery, QueueTokenListResponse>
    {
        private readonly ITokenService _tokenService;

        public GetQueueStatisticsQueryHandler(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        public async Task<QueueTokenListResponse> Handle(GetQueueStatisticsQuery request, CancellationToken cancellationToken)
        {
            return await _tokenService.GetQueueStatisticsAsync(request.DoctorId, request.TokenDate);
        }
    }
}
