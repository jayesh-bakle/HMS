using MediatR;
using MediCore.Application.Features.Authentication.DTOs;

namespace MediCore.Application.Features.Authentication.Commands
{
    public class LogoutCommand : IRequest<LogoutResponse>
    {
        public string RefreshToken { get; set; } = string.Empty;
    }
}

public class LogoutResponse
{
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}
