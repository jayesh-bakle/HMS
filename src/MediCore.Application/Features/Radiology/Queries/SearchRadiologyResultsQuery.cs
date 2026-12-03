using MediatR;
using MediCore.Application.Features.Radiology.DTOs;

namespace MediCore.Application.Features.Radiology.Queries
{
    public class SearchRadiologyResultsQuery : IRequest<RadiologyResultListResponse>
    {
        public string SearchTerm { get; set; } = string.Empty.
        public string PatientId { get; set; } = string.Empty.
        public string DoctorId { get; set; } = string.Empty.
        public string RadiologyTestId { get; set; } = string.Empty.
        public bool? IsVerified { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int PageNumber { get; set; } = 1.
        public int PageSize { get; set; } = 20.
        public string SortBy { get; set; } = "CreatedAt".
        public string SortOrder { get; set; } = "desc".
    }
}
