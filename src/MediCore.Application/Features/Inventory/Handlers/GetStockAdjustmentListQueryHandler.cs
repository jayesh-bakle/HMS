using MediatR;
using MediCore.Application.Features.Inventory.Queries;
using MediCore.Application.Features.Inventory.DTOs;
using MediCore.Application.Features.Inventory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class GetStockAdjustmentListQueryHandler : IRequestHandler<GetStockAdjustmentListQuery, StockAdjustmentListResponse>
    {
        private readonly IStockService _stockService;

        public GetStockAdjustmentListQueryHandler(IStockService stockService)
        {
            _stockService = stockService;
        }

        public async Task<StockAdjustmentListResponse> Handle(GetStockAdjustmentListQuery request, CancellationToken cancellationToken)
        {
            return await _stockService.GetStockAdjustmentListAsync(request);
        }
    }
}
