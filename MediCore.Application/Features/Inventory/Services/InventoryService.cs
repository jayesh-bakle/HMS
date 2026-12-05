using MediCore.Application.Common.Interfaces;
using MediCore.Application.Features.Inventory.DTOs;
using MediCore.Application.Features.Inventory.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Inventory.Services
{
    public class ProductService : IProductService
    {
        private readonly IApplicationDbContext _context;
        public ProductService(IApplicationDbContext context) { _context = context; }

        public async Task<ProductResponse> CreateProductAsync(CreateProductRequest request)
        {
            var product = new Product
            {
                Name = request.Name,
                GenericName = request.GenericName,
                BrandName = request.BrandName,
                Category = request.Category,
                Manufacturer = request.Manufacturer,
                Unit = request.Unit,
                Strength = request.Strength,
                HSNCode = request.HSNCode,
                GSTRate = request.GSTRate,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return MapToResponse(product);
        }

        public async Task<ProductResponse?> GetProductByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var p = await _context.Products.FirstOrDefaultAsync(p => p.Id == guid);
            if (p == null) return null;
            return MapToResponse(p);
        }

        public async Task<ProductResponse?> UpdateProductAsync(string id, UpdateProductRequest request)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var p = await _context.Products.FirstOrDefaultAsync(p => p.Id == guid);
            if (p == null) return null;
            p.Name = request.Name;
            p.GenericName = request.GenericName;
            p.BrandName = request.BrandName;
            p.Category = request.Category;
            p.Manufacturer = request.Manufacturer;
            p.Unit = request.Unit;
            p.Strength = request.Strength;
            p.HSNCode = request.HSNCode;
            p.GSTRate = request.GSTRate;
            p.IsActive = request.IsActive ?? p.IsActive;
            p.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return MapToResponse(p);
        }

        public async Task<bool> DeleteProductAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return false;
            var p = await _context.Products.FirstOrDefaultAsync(p => p.Id == guid);
            if (p == null) return false;
            _context.Products.Remove(p);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ProductListResponse> GetProductsAsync(string? category = null, int pageNumber = 1, int pageSize = 20)
        {
            var query = _context.Products.AsQueryable();
            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(p => p.Category == category);
            var total = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return new ProductListResponse
            {
                Products = items.Select(MapToResponse).ToList(),
                TotalCount = total
            };
        }

        private static ProductResponse MapToResponse(Product p)
        {
            return new ProductResponse
            {
                Id = p.Id.ToString(),
                Name = p.Name,
                GenericName = p.GenericName,
                BrandName = p.BrandName,
                Category = p.Category,
                Manufacturer = p.Manufacturer,
                Unit = p.Unit,
                Strength = p.Strength,
                HSNCode = p.HSNCode,
                GSTRate = p.GSTRate,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt
            };
        }
    }

    public class StockService : IStockService
    {
        private readonly IApplicationDbContext _context;
        public StockService(IApplicationDbContext context) { _context = context; }

        public async Task<StockAdjustmentResponse> CreateStockAdjustmentAsync(CreateStockAdjustmentRequest request)
        {
            var adjustment = new StockAdjustment
            {
                ProductId = Guid.Parse(request.ProductId),
                Quantity = request.Quantity,
                AdjustmentType = request.AdjustmentType,
                Reason = request.Reason,
                CreatedAt = DateTime.UtcNow
            };
            _context.StockAdjustments.Add(adjustment);
            await _context.SaveChangesAsync();
            return new StockAdjustmentResponse
            {
                Id = adjustment.Id.ToString(),
                ProductId = adjustment.ProductId.ToString(),
                ProductName = string.Empty,
                Quantity = adjustment.Quantity,
                AdjustmentType = adjustment.AdjustmentType,
                Reason = adjustment.Reason,
                CreatedAt = adjustment.CreatedAt
            };
        }

        public async Task<List<StockLevelResponse>> GetStockLevelsAsync()
        {
            var products = await _context.Products.ToListAsync();
            var adjustments = await _context.StockAdjustments.ToListAsync();
            return products.Select(p =>
            {
                var inStock = adjustments.Where(a => a.ProductId == p.Id && a.AdjustmentType == "In").Sum(a => a.Quantity);
                var outStock = adjustments.Where(a => a.ProductId == p.Id && a.AdjustmentType == "Out").Sum(a => a.Quantity);
                var current = inStock - outStock;
                return new StockLevelResponse
                {
                    ProductId = p.Id.ToString(),
                    ProductName = p.Name,
                    CurrentStock = current,
                    MinStockLevel = 10,
                    IsLowStock = current < 10
                };
            }).ToList();
        }
    }
}
