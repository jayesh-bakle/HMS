using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.Inventory.DTOs
{
    public class CreateProductRequest
    {
        [Required][MaxLength(200)] public string Name { get; set; } = string.Empty;
        [MaxLength(200)] public string GenericName { get; set; } = string.Empty;
        [MaxLength(200)] public string BrandName { get; set; } = string.Empty;
        [MaxLength(100)] public string Category { get; set; } = string.Empty;
        [MaxLength(200)] public string Manufacturer { get; set; } = string.Empty;
        [MaxLength(50)] public string Unit { get; set; } = string.Empty;
        [MaxLength(100)] public string Strength { get; set; } = string.Empty;
        [MaxLength(20)] public string HSNCode { get; set; } = string.Empty;
        [Range(0, double.MaxValue)] public decimal? GSTRate { get; set; }
        public bool IsActive { get; set; } = true;
    }
    public class UpdateProductRequest
    {
        [Required] public string ProductId { get; set; } = string.Empty;
        [MaxLength(200)] public string Name { get; set; } = string.Empty;
        [MaxLength(200)] public string GenericName { get; set; } = string.Empty;
        [MaxLength(200)] public string BrandName { get; set; } = string.Empty;
        [MaxLength(100)] public string Category { get; set; } = string.Empty;
        [MaxLength(200)] public string Manufacturer { get; set; } = string.Empty;
        [MaxLength(50)] public string Unit { get; set; } = string.Empty;
        [MaxLength(100)] public string Strength { get; set; } = string.Empty;
        [MaxLength(20)] public string HSNCode { get; set; } = string.Empty;
        [Range(0, double.MaxValue)] public decimal? GSTRate { get; set; }
        public bool? IsActive { get; set; }
    }
    public class ProductResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string GenericName { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string Strength { get; set; } = string.Empty;
        public string HSNCode { get; set; } = string.Empty;
        public decimal? GSTRate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    public class ProductListResponse
    {
        public List<ProductResponse> Products { get; set; } = new();
        public int TotalCount { get; set; }
    }
    public class CreateStockAdjustmentRequest
    {
        [Required] public string ProductId { get; set; } = string.Empty;
        [Required][Range(1, int.MaxValue)] public int Quantity { get; set; } = 1;
        [Required] public string AdjustmentType { get; set; } = string.Empty;
        [MaxLength(500)] public string Reason { get; set; } = string.Empty;
    }
    public class StockAdjustmentResponse
    {
        public string Id { get; set; } = string.Empty;
        public string ProductId { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string AdjustmentType { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
    public class StockLevelResponse
    {
        public string ProductId { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int CurrentStock { get; set; }
        public int MinStockLevel { get; set; }
        public bool IsLowStock { get; set; }
    }
}
