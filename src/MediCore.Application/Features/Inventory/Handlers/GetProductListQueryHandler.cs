using MediatR;
using MediCore.Application.Features.Inventory.Queries;
using MediCore.Application.Features.Inventory.DTOs;
using MediCore.Application.Features.Inventory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class GetProductListQueryHandler : IRequestHandler<GetProductListQuery, ProductListResponse>
    {
        private readonly IProductService _productService;

        public GetProductListQueryHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<ProductListResponse> Handle(GetProductListQuery request, CancellationToken cancellationToken)
        {
            return await _productService.GetProductListAsync(request);
        }
    }
}
