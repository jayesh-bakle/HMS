using MediatR;
using MediCore.Application.Features.Inventory.Queries;
using MediCore.Application.Features.Inventory.DTOs;
using MediCore.Application.Features.Inventory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class GetPurchaseOrdersByVendorQueryHandler : IRequestHandler<GetPurchaseOrdersByVendorQuery, PurchaseOrderListResponse>
    {
        private readonly IPurchaseOrderService _purchaseOrderService;

        public GetPurchaseOrdersByVendorQueryHandler(IPurchaseOrderService purchaseOrderService)
        {
            _purchaseOrderService = purchaseOrderService;
        }

        public async Task<PurchaseOrderListResponse> Handle(GetPurchaseOrdersByVendorQuery request, CancellationToken cancellationToken)
        {
            return await _purchaseOrderService.GetPurchaseOrdersByVendorAsync(request.VendorId, request.OrderDateFrom, request.OrderDateTo, request.Status, request.PageNumber, request.PageSize, request.SortBy, request.SortOrder);
        }
    }
}
