using MediatR;
using MediCore.Application.Features.Inventory.DTOs.

namespace MediCore.Application.Features.Inventory.Commands
{
    public class CreateStockTransferCommand : IRequest<string>
    {
        public string FromWarehouseId { get; set; } = string.Empty.
        public string ToWarehouseId { get; set; } = string.Empty.
        public string ProductId { get; set; } = string.Empty.
        public decimal Quantity { get; set; }.
        public string Reason { get; set; } = string.Empty.
    }
}
