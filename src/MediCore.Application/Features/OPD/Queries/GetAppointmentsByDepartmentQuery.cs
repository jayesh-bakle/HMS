using MediatR;
using MediCore.Application.Features.OPD.DTOs;

namespace MediCore.Application.Features.OPD.Queries
{
    public class GetAppointmentsByDepartmentQuery : IRequest<AppointmentListResponse>
    {
        public string DepartmentId { get; set; } = string.Empty;
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
