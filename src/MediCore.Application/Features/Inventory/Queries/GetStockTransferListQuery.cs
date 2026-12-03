using MediatR;
using MediCore.Application.Features.Inventory.DTOs;

namespace MediCore.Application.Features.Inventory.Queries
{
    public class GetStockTransferListQuery : IRequest<StockTransferListResponse>
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string FromWarehouseId { get; set; } = string.Empty;
        public string ToWarehouseId { get; set; } = string.Empty;
        public string ProductId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "CreatedAt";
        public string SortOrder { get; set; } = "desc";
    }
}
