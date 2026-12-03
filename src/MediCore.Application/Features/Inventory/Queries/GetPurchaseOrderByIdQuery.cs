using MediatR;
using MediCore.Application.Features.Inventory.DTOs;

namespace MediCore.Application.Features.Inventory.Queries
{
    public class GetPurchaseOrderByIdQuery : IRequest<PurchaseOrderResponse>
    {
        public string PurchaseOrderId { get; set; } = string.Empty;
    }
}
