using MediatR;
using MediCore.Application.Features.Authentication.Queries;
using MediCore.Application.Features.Authentication.DTOs;
using MediCore.Application.Features.Authentication.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Authentication.Handlers
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserInfo>
    {
        private readonly IAuthService _authService;

        public GetUserByIdQueryHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<UserInfo> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            return await _authService.GetUserByIdAsync(request.UserId);
        }
    }
}
