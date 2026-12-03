using MediatR;
using MediCore.Application.Features.Radiology.DTOs;

namespace MediCore.Application.Features.Radiology.Queries
{
    public class GetRadiologyResultsByPatientQuery : IRequest<RadiologyResultListResponse>
    {
        public string PatientId { get; set; } = string.Empty.
        public bool? IsVerified { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int PageNumber { get; set; } = 1.
        public int PageSize { get; set; } = 20.
        public string SortBy { get; set; } = "CreatedAt".
        public string SortOrder { get; set; } = "desc".
    }
}
