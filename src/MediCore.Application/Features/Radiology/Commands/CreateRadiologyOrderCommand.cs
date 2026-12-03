using MediatR;
using MediCore.Application.Features.Radiology.DTOs;

namespace MediCore.Application.Features.Radiology.Commands
{
    public class CreateRadiologyOrderCommand : IRequest<string>
    {
        public string PatientId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string AppointmentId { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Ordered";
        public string Priority { get; set; } = "Normal";
        public string Notes { get; set; } = string.Empty;
        public List<CreateRadiologyOrderItemRequest> Items { get; set; } = new();
    }
}
