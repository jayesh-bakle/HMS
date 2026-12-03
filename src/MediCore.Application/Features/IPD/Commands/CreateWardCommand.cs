using MediatR;
using MediCore.Application.Features.IPD.DTOs;

namespace MediCore.Application.Features.IPD.Commands
{
    public class CreateWardCommand : IRequest<string>
    {
        public string DepartmentId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string WardType { get; set; } = string.Empty;
        public int TotalBeds { get; set; } = 0;
        public int OccupiedBeds { get; set; } = 0;
        public int AvailableBeds { get; set; } = 0;
        public int ReservedBeds { get; set; } = 0;
        public int MaintenanceBeds { get; set; } = 0;
    }
}
