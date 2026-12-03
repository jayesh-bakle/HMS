using MediatR;
using MediCore.Application.Features.Authentication.DTOs;

namespace MediCore.Application.Features.Authentication.Queries
{
    public class GetUserByIdQuery : IRequest<UserInfo>
    {
        public string UserId { get; set; } = string.Empty;
    }
}
