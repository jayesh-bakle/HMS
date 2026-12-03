using MediatR;
using MediCore.Application.Features.IPD.DTOs;

namespace MediCore.Application.Features.IPD.Queries
{
    public class GetAdmissionsByDoctorQuery : IRequest<AdmissionListResponse>
    {
        public string DoctorId { get; set; } = string.Empty;
        public DateTime? AdmissionDateFrom { get; set; }
        public DateTime? AdmissionDateTo { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
