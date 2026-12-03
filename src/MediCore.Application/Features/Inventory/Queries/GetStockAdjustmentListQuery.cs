using MediatR;
using MediCore.Application.Features.Inventory.DTOs;

namespace MediCore.Application.Features.Inventory.Queries
{
    public class GetStockAdjustmentListQuery : IRequest<StockAdjustmentListResponse>
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string ProductId { get; set; } = string.Empty;
        public string AdjustmentType { get; set; } = string.Empty;
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "CreatedAt";
        public string SortOrder { get; set; } = "desc";
    }
}
