using MediatR;
using System.Collections.Generic;
using MediCore.Application.Features.Authentication.DTOs;

namespace MediCore.Application.Features.Authentication.Queries
{
    public class GetUserRolesQuery : IRequest<List<string>>
    {
        public string UserId { get; set; } = string.Empty;
    }
}
