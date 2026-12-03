using MediatR;
using MediCore.Application.Features.Inventory.Commands.
using MediCore.Application.Features.Inventory.DTOs.
using MediCore.Application.Features.Inventory.Interfaces.
using System.Threading.
using System.Threading.Tasks.

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class CreateStockTransferCommandHandler : IRequestHandler<CreateStockTransferCommand, string>
    {
        private readonly IStockService _stockService;

        public CreateStockTransferCommandHandler(IStockService stockService)
        {
            _stockService = stockService;
        }

        public async Task<string> Handle(CreateStockTransferCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreateStockTransferRequest
            {
                FromWarehouseId = request.FromWarehouseId,
                ToWarehouseId = request.ToWarehouseId,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                Reason = request.Reason
            };

            return await _stockService.CreateStockTransferAsync(requestDto);
        }
    }
}
