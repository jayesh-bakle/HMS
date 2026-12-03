using MediatR;
using MediCore.Application.Features.Authentication.Queries;
using MediCore.Application.Features.Authentication.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Authentication.Handlers
{
    public class GetUserRolesQueryHandler : IRequestHandler<GetUserRolesQuery, List<string>>
    {
        private readonly IAuthService _authService;

        public GetUserRolesQueryHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<List<string>> Handle(GetUserRolesQuery request, CancellationToken cancellationToken)
        {
            return await _authService.GetUserRolesAsync(request.UserId);
        }
    }
}
