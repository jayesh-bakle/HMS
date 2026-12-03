using MediatR;
using MediCore.Application.Features.Clinical.DTOs;

namespace MediCore.Application.Features.Clinical.Commands
{
    public class CreatePrescriptionCommand : IRequest<string>
    {
        public string PatientId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string AppointmentId { get; set; } = string.Empty;
        public DateTime PrescriptionDate { get; set; } = DateTime.UtcNow;
        public string Notes { get; set; } = string.Empty;
        public List<PrescriptionItemRequest> Items { get; set; } = new();
    }
}
