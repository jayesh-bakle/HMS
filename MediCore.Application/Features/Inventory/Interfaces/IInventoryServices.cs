using MediCore.Application.Features.Inventory.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Inventory.Interfaces
{
    public interface IProductService
    {
        Task<ProductResponse> CreateProductAsync(CreateProductRequest request);
        Task<ProductResponse?> GetProductByIdAsync(string id);
        Task<ProductResponse?> UpdateProductAsync(string id, UpdateProductRequest request);
        Task<bool> DeleteProductAsync(string id);
        Task<ProductListResponse> GetProductsAsync(string? category = null, int pageNumber = 1, int pageSize = 20);
    }
    public interface IStockService
    {
        Task<StockAdjustmentResponse> CreateStockAdjustmentAsync(CreateStockAdjustmentRequest request);
        Task<List<StockLevelResponse>> GetStockLevelsAsync();
    }
}
