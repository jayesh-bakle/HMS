using MediatR;
using MediCore.Application.Features.OPD.Queries;
using MediCore.Application.Features.OPD.DTOs;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class GetTokenByIdQueryHandler : IRequestHandler<GetTokenByIdQuery, QueueTokenResponse>
    {
        private readonly ITokenService _tokenService;

        public GetTokenByIdQueryHandler(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        public async Task<QueueTokenResponse> Handle(GetTokenByIdQuery request, CancellationToken cancellationToken)
        {
            return await _tokenService.GetTokenByIdAsync(request.TokenId);
        }
    }
}
