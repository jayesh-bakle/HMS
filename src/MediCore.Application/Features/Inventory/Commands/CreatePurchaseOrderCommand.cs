using MediatR;
using MediCore.Application.Features.Inventory.DTOs;

namespace MediCore.Application.Features.Inventory.Commands
{
    public class CreatePurchaseOrderCommand : IRequest<string>
    {
        public string VendorId { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public DateTime? ExpectedDeliveryDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public List<CreatePurchaseOrderItemRequest> Items { get; set; } = new();
    }
}
