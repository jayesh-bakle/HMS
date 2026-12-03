using MediatR;
using MediCore.Application.Features.Inventory.Commands;
using MediCore.Application.Features.Inventory.DTOs;
using MediCore.Application.Features.Inventory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class UpdatePurchaseOrderCommandHandler : IRequestHandler<UpdatePurchaseOrderCommand, bool>
    {
        private readonly IPurchaseOrderService _purchaseOrderService;

        public UpdatePurchaseOrderCommandHandler(IPurchaseOrderService purchaseOrderService)
        {
            _purchaseOrderService = purchaseOrderService;
        }

        public async Task<bool> Handle(UpdatePurchaseOrderCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new UpdatePurchaseOrderRequest
            {
                PurchaseOrderId = request.PurchaseOrderId,
                Status = request.Status,
                ExpectedDeliveryDate = request.ExpectedDeliveryDate,
                Notes = request.Notes
            };

            return await _purchaseOrderService.UpdatePurchaseOrderAsync(requestDto);
        }
    }
}
