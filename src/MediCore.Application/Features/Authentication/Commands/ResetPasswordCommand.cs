using MediatR;
using MediCore.Application.Features.Authentication.DTOs;

namespace MediCore.Application.Features.Authentication.Commands
{
    public class ResetPasswordCommand : IRequest<ResetPasswordResponse>
    {
        public string Token { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
