using MediatR;
using MediCore.Application.Features.IPD.DTOs;

namespace MediCore.Application.Features.IPD.Queries
{
    public class GetWardByIdQuery : IRequest<WardResponse>
    {
        public string WardId { get; set; } = string.Empty;
    }
}
