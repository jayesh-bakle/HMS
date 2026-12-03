using MediatR;
using MediCore.Application.Features.Laboratory.DTOs;

namespace MediCore.Application.Features.Laboratory.Queries
{
    public class SearchLabResultsQuery : IRequest<LabResultListResponse>
    {
        public string SearchTerm { get; set; } = string.Empty.
        public string PatientId { get; set; } = string.Empty.
        public string DoctorId { get; set; } = string.Empty.
        public string LabTestId { get; set; } = string.Empty.
        public bool? IsAbnormal { get; set; }
        public bool? IsVerified { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int PageNumber { get; set; } = 1.
        public int PageSize { get; set; } = 20.
        public string SortBy { get; set; } = "CreatedAt".
        public string SortOrder { get; set; } = "desc".
    }
}
