using MediatR;
using MediCore.Application.Features.Authentication.Queries;
using MediCore.Application.Features.Authentication.DTOs;
using MediCore.Application.Features.Authentication.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Authentication.Handlers
{
    public class ValidateTokenQueryHandler : IRequestHandler<ValidateTokenQuery, ValidateTokenResponse>
    {
        private readonly IAuthService _authService;

        public ValidateTokenQueryHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<ValidateTokenResponse> Handle(ValidateTokenQuery request, CancellationToken cancellationToken)
        {
            var isValid = await _authService.ValidateTokenAsync(request.Token);
            if (!isValid)
            {
                return new ValidateTokenResponse
                {
                    IsValid = false,
                    ErrorMessage = "Invalid or expired token"
                };
            }

            // In a real implementation, you'd get the user from the token
            // For now, return a basic response
            return new ValidateTokenResponse
            {
                IsValid = true,
                User = new UserInfo()
            };
        }
    }
}
