using MediatR;
using MediCore.Application.Features.Inventory.DTOs.

namespace MediCore.Application.Features.Inventory.Commands
{
    public class UpdatePurchaseOrderCommand : IRequest<bool>
    {
        public string PurchaseOrderId { get; set; } = string.Empty.
        public string Status { get; set; } = string.Empty.
        public DateTime? ExpectedDeliveryDate { get; set; }.
        public string Notes { get; set; } = string.Empty.
    }
}
