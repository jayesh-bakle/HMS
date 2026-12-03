using MediatR;
using MediCore.Application.Features.Clinical.DTOs;

namespace MediCore.Application.Features.Clinical.Queries
{
    public class GetPrescriptionsByDoctorQuery : IRequest<PrescriptionListResponse>
    {
        public string DoctorId { get; set; } = string.Empty;
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string Status { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "PrescriptionDate";
        public string SortOrder { get; set; } = "desc";
    }
}
