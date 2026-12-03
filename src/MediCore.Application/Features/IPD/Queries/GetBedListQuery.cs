using MediatR;
using MediCore.Application.Features.IPD.DTOs;

namespace MediCore.Application.Features.IPD.Queries
{
    public class GetBedListQuery : IRequest<BedListResponse>
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string WardId { get; set; } = string.Empty;
        public string BedType { get; set; } = string.Empty;
        public string BedStatus { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "BedNumber";
        public string SortOrder { get; set; } = "asc";
    }
}
