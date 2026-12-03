using MediatR;
using MediCore.Application.Features.Authentication.Commands;
using MediCore.Application.Features.Authentication.DTOs;
using MediCore.Application.Features.Authentication.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Authentication.Handlers
{
    public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, ChangePasswordResponse>
    {
        private readonly IAuthService _authService;

        public ChangePasswordCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<ChangePasswordResponse> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            // Note: In a real implementation, you'd get the userId from the current user context
            // For now, we'll pass it as a parameter or get from claims
            return await _authService.ChangePasswordAsync("", new ChangePasswordRequest
            {
                CurrentPassword = request.CurrentPassword,
                NewPassword = request.NewPassword,
                ConfirmPassword = request.ConfirmPassword
            });
        }
    }
}
