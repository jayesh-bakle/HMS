using MediatR;
using MediCore.Application.Features.Inventory.DTOs;

namespace MediCore.Application.Features.Inventory.Queries
{
    public class GetStockReportQuery : IRequest<StockReportResponse>
    {
        public string Category { get; set; } = string.Empty;
        public bool? IsLowStock { get; set; }
        public bool? IsOutOfStock { get; set; }
    }
}
