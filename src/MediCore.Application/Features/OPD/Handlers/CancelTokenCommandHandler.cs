using MediatR;
using MediCore.Application.Features.OPD.Commands;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class CancelTokenCommandHandler : IRequestHandler<CancelTokenCommand, bool>
    {
        private readonly ITokenService _tokenService;

        public CancelTokenCommandHandler(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        public async Task<bool> Handle(CancelTokenCommand request, CancellationToken cancellationToken)
        {
            return await _tokenService.CancelTokenAsync(request.TokenId, request.Reason);
        }
    }
}
