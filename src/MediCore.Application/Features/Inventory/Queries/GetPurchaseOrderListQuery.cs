using MediatR;
using MediCore.Application.Features.Inventory.DTOs;

namespace MediCore.Application.Features.Inventory.Queries
{
    public class GetPurchaseOrderListQuery : IRequest<PurchaseOrderListResponse>
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string VendorId { get; set; } = string.Empty;
        public string PONumber { get; set; } = string.Empty;
        public DateTime? OrderDateFrom { get; set; }
        public DateTime? OrderDateTo { get; set; }
        public string Status { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "OrderDate";
        public string SortOrder { get; set; } = "desc";
    }
}
