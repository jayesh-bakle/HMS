using MediatR;
using MediCore.Application.Features.OPD.Commands;
using MediCore.Application.Features.OPD.DTOs;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class GenerateTokenCommandHandler : IRequestHandler<GenerateTokenCommand, TokenResponse>
    {
        private readonly ITokenService _tokenService;

        public GenerateTokenCommandHandler(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        public async Task<TokenResponse> Handle(GenerateTokenCommand request, CancellationToken cancellationToken)
        {
            return await _tokenService.GenerateTokenAsync(request.AppointmentId);
        }
    }
}
