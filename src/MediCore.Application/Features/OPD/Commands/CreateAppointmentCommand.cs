using MediatR;
using MediCore.Application.Features.OPD.DTOs;

namespace MediCore.Application.Features.OPD.Commands
{
    public class CreateAppointmentCommand : IRequest<string>
    {
        public string PatientId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DepartmentId { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = "Scheduled";
        public string Priority { get; set; } = "Normal";
        public string Reason { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
