using MediatR;
using MediCore.Application.Features.IPD.DTOs;

namespace MediCore.Application.Features.IPD.Queries
{
    public class GetBedByIdQuery : IRequest<BedResponse>
    {
        public string BedId { get; set; } = string.Empty;
    }
}
