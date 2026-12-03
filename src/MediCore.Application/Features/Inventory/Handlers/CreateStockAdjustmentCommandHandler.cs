using MediatR;
using MediCore.Application.Features.Inventory.Commands.
using MediCore.Application.Features.Inventory.DTOs.
using MediCore.Application.Features.Inventory.Interfaces.
using System.Threading.
using System.Threading.Tasks.

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class CreateStockAdjustmentCommandHandler : IRequestHandler<CreateStockAdjustmentCommand, string>
    {
        private readonly IStockService _stockService;

        public CreateStockAdjustmentCommandHandler(IStockService stockService)
        {
            _stockService = stockService;
        }

        public async Task<string> Handle(CreateStockAdjustmentCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreateStockAdjustmentRequest
            {
                ProductId = request.ProductId,
                AdjustmentType = request.AdjustmentType,
                Quantity = request.Quantity,
                Reason = request.Reason,
                ReferenceNumber = request.ReferenceNumber
            };

            return await _stockService.CreateStockAdjustmentAsync(requestDto);
        }
    }
}
