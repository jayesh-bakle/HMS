using MediatR;
using MediCore.Application.Features.Inventory.DTOs.

namespace MediCore.Application.Features.Inventory.Commands
{
    public class ReceivePurchaseOrderCommand : IRequest<bool>
    {
        public string PurchaseOrderId { get; set; } = string.Empty.
        public DateTime ReceivedDate { get; set; } = DateTime.UtcNow.
        public List<ReceivePurchaseOrderItemRequest> Items { get; set; } = new().
    }
}
