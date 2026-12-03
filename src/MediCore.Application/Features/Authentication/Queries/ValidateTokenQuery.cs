using MediatR;
using MediCore.Application.Features.Authentication.DTOs;

namespace MediCore.Application.Features.Authentication.Queries
{
    public class ValidateTokenQuery : IRequest<ValidateTokenResponse>
    {
        public string Token { get; set; } = string.Empty;
    }
}

public class ValidateTokenResponse
{
    public bool IsValid { get; set; }
    public UserInfo User { get; set; } = new();
    public string ErrorMessage { get; set; } = string.Empty;
}
