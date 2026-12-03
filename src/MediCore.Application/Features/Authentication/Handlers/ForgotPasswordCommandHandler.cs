using MediatR;
using MediCore.Application.Features.Authentication.Commands;
using MediCore.Application.Features.Authentication.DTOs;
using MediCore.Application.Features.Authentication.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Authentication.Handlers
{
    public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, ForgotPasswordResponse>
    {
        private readonly IAuthService _authService;

        public ForgotPasswordCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<ForgotPasswordResponse> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            return await _authService.ForgotPasswordAsync(new ForgotPasswordRequest
            {
                Email = request.Email
            });
        }
    }
}
