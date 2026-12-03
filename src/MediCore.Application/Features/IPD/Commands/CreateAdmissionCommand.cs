using MediatR;
using MediCore.Application.Features.IPD.DTOs;

namespace MediCore.Application.Features.IPD.Commands
{
    public class CreateAdmissionCommand : IRequest<string>
    {
        public string PatientId { get; set; } = string.Empty;
        public string WardId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public DateTime AdmissionDate { get; set; } = DateTime.UtcNow;
        public string AdmissionType { get; set; } = string.Empty; // Emergency, Planned, Transfer
        public string Status { get; set; } = "Admitted";
        public string Notes { get; set; } = string.Empty;
        public List<CreateAdmissionItemRequest> Items { get; set; } = new();
    }
}
