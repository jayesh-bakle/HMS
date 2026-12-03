using MediatR;
using MediCore.Application.Features.Inventory.Commands;
using MediCore.Application.Features.Inventory.DTOs;
using MediCore.Application.Features.Inventory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class CreatePurchaseOrderCommandHandler : IRequestHandler<CreatePurchaseOrderCommand, string>
    {
        private readonly IPurchaseOrderService _purchaseOrderService;

        public CreatePurchaseOrderCommandHandler(IPurchaseOrderService purchaseOrderService)
        {
            _purchaseOrderService = purchaseOrderService;
        }

        public async Task<string> Handle(CreatePurchaseOrderCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreatePurchaseOrderRequest
            {
                VendorId = request.VendorId,
                OrderDate = request.OrderDate,
                ExpectedDeliveryDate = request.ExpectedDeliveryDate,
                Notes = request.Notes,
                Items = request.Items
            };

            return await _purchaseOrderService.CreatePurchaseOrderAsync(requestDto);
        }
    }
}
