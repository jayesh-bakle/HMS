using MediatR;
using MediCore.Application.Features.IPD.DTOs;

namespace MediCore.Application.Features.IPD.Commands
{
    public class UpdateAdmissionCommand : IRequest<bool>
    {
        public string AdmissionId { get; set; } = string.Empty;
        public string WardId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public DateTime? DischargeDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
