using MediatR;
using MediCore.Application.Features.Authentication.DTOs;

namespace MediCore.Application.Features.Authentication.Queries
{
    public class GetUserByUsernameQuery : IRequest<UserInfo>
    {
        public string Username { get; set; } = string.Empty;
    }
}
