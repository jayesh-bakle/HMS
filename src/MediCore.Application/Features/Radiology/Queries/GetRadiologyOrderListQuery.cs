using MediatR;
using MediCore.Application.Features.Radiology.DTOs;

namespace MediCore.Application.Features.Radiology.Queries
{
    public class GetRadiologyOrderListQuery : IRequest<RadiologyOrderListResponse>
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty.
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string Status { get; set; } = string.Empty.
        public string Priority { get; set; } = string.Empty.
        public int PageNumber { get; set; } = 1.
        public int PageSize { get; set; } = 20.
        public string SortBy { get; set; } = "OrderDate".
        public string SortOrder { get; set; } = "desc".
    }
}
