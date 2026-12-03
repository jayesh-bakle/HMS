using MediatR;
using MediCore.Application.Features.Authentication.Queries;
using MediCore.Application.Features.Authentication.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Authentication.Handlers
{
    public class GetUserPermissionsQueryHandler : IRequestHandler<GetUserPermissionsQuery, List<string>>
    {
        private readonly IAuthService _authService;

        public GetUserPermissionsQueryHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<List<string>> Handle(GetUserPermissionsQuery request, CancellationToken cancellationToken)
        {
            return await _authService.GetUserPermissionsAsync(request.UserId);
        }
    }
}
