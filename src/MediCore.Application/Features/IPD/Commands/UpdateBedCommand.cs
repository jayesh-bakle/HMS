using MediatR;
using MediCore.Application.Features.IPD.DTOs;

namespace MediCore.Application.Features.IPD.Commands
{
    public class UpdateBedCommand : IRequest<bool>
    {
        public string BedId { get; set; } = string.Empty;
        public string BedNumber { get; set; } = string.Empty;
        public string BedType { get; set; } = string.Empty;
        public string BedStatus { get; set; } = string.Empty;
    }
}
