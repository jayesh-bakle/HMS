using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Services
{
    public class ProductService : IProductService
    {
        private readonly IApplicationDbContext _context;

        public ProductService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateProductAsync(CreateProductRequest request)
        {
            var product = new Product
            {
                Id = Guid.NewGuid(),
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
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = Guid.Empty
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return product.Id.ToString();
        }

        public async Task<bool> UpdateProductAsync(UpdateProductRequest request)
        {
            if (!Guid.TryParse(request.ProductId, out var productGuid))
                return false;

            var product = await _context.Products.FindAsync(Guid.Parse(request.ProductId));
            if (product == null)
                return false;

            if (!string.IsNullOrEmpty(request.Name))
                product.Name = request.Name;

            if (!string.IsNullOrEmpty(request.Category))
                product.Category = request.Category;

            if (!string.IsNullOrEmpty(request.SubCategory))
                product.SubCategory = request.SubCategory;

            if (!string.IsNullOrEmpty(request.Unit))
                product.Unit = request.Unit;

            if (!string.IsNullOrEmpty(request.Manufacturer))
                product.Manufacturer = request.Manufacturer;

            if (!string.IsNullOrEmpty(request.HSNCode))
                product.HSNCode = request.HSNCode;

            if (request.GSTRate.HasValue)
                product.GSTRate = request.GSTRate.Value;

            if (request.MinStockLevel.HasValue)
                product.MinStockLevel = request.MinStockLevel.Value;

            if (request.MaxStockLevel.HasValue)
                product.MaxStockLevel = request.MaxStockLevel.Value;

            if (request.ReorderLevel.HasValue)
                product.ReorderLevel = request.ReorderLevel.Value;

            if (request.IsActive.HasValue)
                product.IsActive = request.IsActive.Value;

            product.UpdatedAt = DateTime.UtcNow;
            product.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProductAsync(string productId)
        {
            if (!Guid.TryParse(productId, out var productGuid))
                return false;

            var product = await _context.Products.FindAsync(Guid.Parse(productId));
            if (product == null)
                return false;

            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;
            product.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ProductResponse> GetProductByIdAsync(string productId)
        {
            if (!Guid.TryParse(productId, out var productGuid))
                return null;

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == Guid.Parse(productId) && p.IsActive);

            if (product == null)
                return null;

            return MapToProductResponse(product);
        }

        public async Task<ProductListResponse> GetProductListAsync(ProductSearchRequest request)
        {
            var query = _context.Products.Where(p => p.IsActive);

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(p => p.Name.Contains(request.SearchTerm) || 
                                        p.Category.Contains(request.SearchTerm) ||
                                        p.Manufacturer.Contains(request.SearchTerm));

            if (!string.IsNullOrEmpty(request.Category))
                query = query.Where(p => p.Category == request.Category);

            if (!string.IsNullOrEmpty(request.SubCategory))
                query = query.Where(p => p.SubCategory == request.SubCategory);

            if (!string.IsNullOrEmpty(request.Manufacturer))
                query = query.Where(p => p.Manufacturer == request.Manufacturer);

            if (request.IsActive.HasValue)
                query = query.Where(p => p.IsActive == request.IsActive.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var products = await query
                .OrderBy(p => p.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(p => MapToProductResponse(p))
                .ToListAsync();

            return new ProductListResponse
            {
                Products = products,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<bool> IsProductInStockAsync(string productId, decimal quantity)
        {
            if (!Guid.TryParse(productId, out var productGuid))
                return false;

            var product = await _context.Products.FindAsync(Guid.Parse(productId));
            return product != null && product.IsActive && product.CurrentStock >= quantity;
        }

        public async Task<decimal> GetProductCurrentStockAsync(string productId)
        {
            if (!Guid.TryParse(productId, out var productGuid))
                return 0;

            var product = await _context.Products.FindAsync(Guid.Parse(productId));
            return product?.CurrentStock ?? 0;
        }

        private ProductResponse MapToProductResponse(Product product)
        {
            return new ProductResponse
            {
                Id = product.Id.ToString(),
                Name = product.Name,
                Category = product.Category,
                SubCategory = product.SubCategory,
                Unit = product.Unit,
                Manufacturer = product.Manufacturer,
                HSNCode = product.HSNCode,
                GSTRate = product.GSTRate,
                MinStockLevel = product.MinStockLevel,
                MaxStockLevel = product.MaxStockLevel,
                ReorderLevel = product.ReorderLevel,
                CurrentStock = product.CurrentStock,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt,
                CreatedBy = product.CreatedBy.ToString()
            };
        }
    }
}
