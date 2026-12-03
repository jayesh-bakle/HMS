using MediatR;
using MediCore.Application.Features.Inventory.Commands;
using MediCore.Application.Features.Inventory.DTOs;
using MediCore.Application.Features.Inventory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly IProductService _productService;

        public UpdateProductCommandHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new UpdateProductRequest
            {
                ProductId = request.ProductId,
                Name = request.Name,
                Category = request.Category,
                SubCategory = request.SubCategory,
                Unit = request.Unit,
                Manufacturer = request.Manufacturer,
                HSNCode = request.HSNCode,
                GSTRate = request.GSTRate,
                MinStockLevel = request.MinStockLevel,
                MaxStockLevel = request.MaxStockLevel,
                ReorderLevel = request.ReorderLevel,
                IsActive = request.IsActive
            };

            return await _productService.UpdateProductAsync(requestDto);
        }
    }
}
