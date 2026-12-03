using MediatR;
using MediCore.Application.Features.IPD.DTOs;

namespace MediCore.Application.Features.IPD.Queries
{
    public class GetBedAvailabilityQuery : IRequest<BedListResponse>
    {
        public string WardId { get; set; } = string.Empty;
        public string BedType { get; set; } = string.Empty;
        public string BedStatus { get; set; } = string.Empty;
    }
}
