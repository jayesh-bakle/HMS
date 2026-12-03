using MediatR;
using MediCore.Application.Features.Authentication.Queries;
using MediCore.Application.Features.Authentication.DTOs;
using MediCore.Application.Features.Authentication.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Authentication.Handlers
{
    public class GetUserByUsernameQueryHandler : IRequestHandler<GetUserByUsernameQuery, UserInfo>
    {
        private readonly IAuthService _authService;

        public GetUserByUsernameQueryHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<UserInfo> Handle(GetUserByUsernameQuery request, CancellationToken cancellationToken)
        {
            return await _authService.GetUserByUsernameAsync(request.Username);
        }
    }
}
