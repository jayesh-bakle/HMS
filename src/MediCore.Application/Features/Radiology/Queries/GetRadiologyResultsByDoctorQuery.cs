using MediatR;
using MediCore.Application.Features.Radiology.DTOs;

namespace MediCore.Application.Features.Radiology.Queries
{
    public class GetRadiologyResultsByDoctorQuery : IRequest<RadiologyResultListResponse>
    {
        public string DoctorId { get; set; } = string.Empty.
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public bool? IsVerified { get; set; }
        public int PageNumber { get; set; } = 1.
        public int PageSize { get; set; } = 20.
        public string SortBy { get; set; } = "CreatedAt".
        public string SortOrder { get; set; } = "desc".
    }
}
