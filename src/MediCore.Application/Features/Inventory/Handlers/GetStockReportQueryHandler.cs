using MediatR;
using MediCore.Application.Features.Inventory.Queries.
using MediCore.Application.Features.Inventory.DTOs.
using MediCore.Application.Features.Inventory.Interfaces.
using System.Threading.
using System.Threading.Tasks.

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class GetStockReportQueryHandler : IRequestHandler<GetStockReportQuery, StockReportResponse>
    {
        private readonly IStockService _stockService;

        public GetStockReportQueryHandler(IStockService stockService)
        {
            _stockService = stockService;
        }

        public async Task<StockReportResponse> Handle(GetStockReportQuery request, CancellationToken cancellationToken)
        {
            return await _stockService.GetStockReportAsync(request.Category, request.IsLowStock, request.IsOutOfStock);
        }
    }
}
