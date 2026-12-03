using MediatR;
using MediCore.Application.Features.Inventory.DTOs;

namespace MediCore.Application.Features.Inventory.Queries
{
    public class GetProductListQuery : IRequest<ProductListResponse>
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string SubCategory { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "Name";
        public string SortOrder { get; set; } = "asc";
    }
}
