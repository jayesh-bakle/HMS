using MediatR;
using MediCore.Application.Features.Radiology.DTOs;

namespace MediCore.Application.Features.Radiology.Queries
{
    public class SearchRadiologyTestsQuery : IRequest<RadiologyTestListResponse>
    {
        public string SearchTerm { get; set; } = string.Empty.
        public string Category { get; set; } = string.Empty.
        public string SubCategory { get; set; } = string.Empty.
        public string BodyPart { get; set; } = string.Empty.
        public string Modality { get; set; } = string.Empty.
        public bool? IsActive { get; set; }
        public int PageNumber { get; set; } = 1.
        public int PageSize { get; set; } = 20.
        public string SortBy { get; set; } = "Name".
        public string SortOrder { get; set; } = "asc".
    }
}
