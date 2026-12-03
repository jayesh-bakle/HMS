using MediatR;
using MediCore.Application.Features.Inventory.Commands;
using MediCore.Application.Features.Inventory.DTOs;
using MediCore.Application.Features.Inventory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class ReceivePurchaseOrderCommandHandler : IRequestHandler<ReceivePurchaseOrderCommand, bool>
    {
        private readonly IPurchaseOrderService _purchaseOrderService;

        public ReceivePurchaseOrderCommandHandler(IPurchaseOrderService purchaseOrderService)
        {
            _purchaseOrderService = purchaseOrderService;
        }

        public async Task<bool> Handle(ReceivePurchaseOrderCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new ReceivePurchaseOrderRequest
            {
                PurchaseOrderId = request.PurchaseOrderId,
                ReceivedDate = request.ReceivedDate,
                Items = request.Items
            };

            return await _purchaseOrderService.ReceivePurchaseOrderAsync(requestDto);
        }
    }
}
