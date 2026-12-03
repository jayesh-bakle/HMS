using MediatR;
using MediCore.Application.Features.OPD.DTOs;

namespace MediCore.Application.Features.OPD.Queries
{
    public class GetTokenByIdQuery : IRequest<QueueTokenResponse>
    {
        public string TokenId { get; set; } = string.Empty;
    }
}
