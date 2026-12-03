using MediatR;
using MediCore.Application.Features.OPD.Commands;
using MediCore.Application.Features.OPD.DTOs;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class CallNextTokenCommandHandler : IRequestHandler<CallNextTokenCommand, QueueTokenResponse>
    {
        private readonly ITokenService _tokenService;

        public CallNextTokenCommandHandler(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        public async Task<QueueTokenResponse> Handle(CallNextTokenCommand request, CancellationToken cancellationToken)
        {
            return await _tokenService.CallNextTokenAsync(request.DoctorId, request.TokenDate);
        }
    }
}
