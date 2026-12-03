using MediatR;
using System.Collections.Generic;

namespace MediCore.Application.Features.Authentication.Queries
{
    public class GetUserPermissionsQuery : IRequest<List<string>>
    {
        public string UserId { get; set; } = string.Empty;
    }
}
