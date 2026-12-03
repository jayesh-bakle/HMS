using MediatR;
using MediCore.Application.Features.Inventory.Queries;
using MediCore.Application.Features.Inventory.DTOs;
using MediCore.Application.Features.Inventory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class GetPurchaseOrderListQueryHandler : IRequestHandler<GetPurchaseOrderListQuery, PurchaseOrderListResponse>
    {
        private readonly IPurchaseOrderService _purchaseOrderService;

        public GetPurchaseOrderListQueryHandler(IPurchaseOrderService purchaseOrderService)
        {
            _purchaseOrderService = purchaseOrderService;
        }

        public async Task<PurchaseOrderListResponse> Handle(GetPurchaseOrderListQuery request, CancellationToken cancellationToken)
        {
            return await _purchaseOrderService.GetPurchaseOrderListAsync(request);
        }
    }
}
