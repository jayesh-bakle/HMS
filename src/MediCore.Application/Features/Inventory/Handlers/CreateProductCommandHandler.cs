using MediatR;
using MediCore.Application.Features.Inventory.Commands;
using MediCore.Application.Features.Inventory.DTOs;
using MediCore.Application.Features.Inventory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, string>
    {
        private readonly IProductService _productService;

        public CreateProductCommandHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<string> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreateProductRequest
            {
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

            return await _productService.CreateProductAsync(requestDto);
        }
    }
}
