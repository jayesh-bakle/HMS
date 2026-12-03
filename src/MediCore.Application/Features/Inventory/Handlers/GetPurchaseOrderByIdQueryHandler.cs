using MediatR;
using MediCore.Application.Features.Inventory.Queries.
using MediCore.Application.Features.Inventory.DTOs.
using MediCore.Application.Features.Inventory.Interfaces.
using System.Threading.
using System.Threading.Tasks.

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class GetPurchaseOrderByIdQueryHandler : IRequestHandler<GetPurchaseOrderByIdQuery, PurchaseOrderResponse>
    {
        private readonly IPurchaseOrderService _purchaseOrderService;

        public GetPurchaseOrderByIdQueryHandler(IPurchaseOrderService purchaseOrderService)
        {
            _purchaseOrderService = purchaseOrderService;
        }

        public async Task<PurchaseOrderResponse> Handle(GetPurchaseOrderByIdQuery request, CancellationToken cancellationToken)
        {
            return await _purchaseOrderService.GetPurchaseOrderByIdAsync(request.PurchaseOrderId);
        }
    }
}
