using MediatR;
using MediCore.Application.Features.Inventory.Queries;
using MediCore.Application.Features.Inventory.DTOs;
using MediCore.Application.Features.Inventory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class GetStockTransferListQueryHandler : IRequestHandler<GetStockTransferListQuery, StockTransferListResponse>
    {
        private readonly IStockService _stockService;

        public GetStockTransferListQueryHandler(IStockService stockService)
        {
            _stockService = stockService;
        }

        public async Task<StockTransferListResponse> Handle(GetStockTransferListQuery request, CancellationToken cancellationToken)
        {
            return await _stockService.GetStockTransferListAsync(request);
        }
    }
}
