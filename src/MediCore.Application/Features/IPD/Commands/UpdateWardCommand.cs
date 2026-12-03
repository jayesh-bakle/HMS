using MediatR;
using MediCore.Application.Features.IPD.DTOs;

namespace MediCore.Application.Features.IPD.Commands
{
    public class UpdateWardCommand : IRequest<bool>
    {
        public string WardId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string WardType { get; set; } = string.Empty;
        public int? TotalBeds { get; set; }
        public int? OccupiedBeds { get; set; }
        public int? AvailableBeds { get; set; }
        public int? ReservedBeds { get; set; }
        public int? MaintenanceBeds { get; set; }
    }
}
