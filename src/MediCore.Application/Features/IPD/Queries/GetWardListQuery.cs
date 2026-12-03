using MediatR;
using MediCore.Application.Features.IPD.DTOs;

namespace MediCore.Application.Features.IPD.Queries
{
    public class GetWardListQuery : IRequest<WardListResponse>
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string DepartmentId { get; set; } = string.Empty;
        public string WardType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "Name";
        public string SortOrder { get; set; } = "asc";
    }
}
