using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.Inventory.DTOs
{
    public class CreateProductRequest
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [MaxLength(100)]
        public string SubCategory { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Unit { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Manufacturer { get; set; } = string.Empty;

        [MaxLength(50)]
        public string HSNCode { get; set; } = string.Empty;

        public decimal GSTRate { get; set; } = 0;

        public decimal MinStockLevel { get; set; } = 0;

        public decimal MaxStockLevel { get; set; } = 0;

        public decimal ReorderLevel { get; set; } = 0;

        public bool IsActive { get; set; } = true;
    }

    public class UpdateProductRequest
    {
        [Required]
        public string ProductId { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [MaxLength(100)]
        public string SubCategory { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Unit { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Manufacturer { get; set; } = string.Empty;

        [MaxLength(50)]
        public string HSNCode { get; set; } = string.Empty;

        public decimal? GSTRate { get; set; }

        public decimal? MinStockLevel { get; set; }

        public decimal? MaxStockLevel { get; set; }

        public decimal? ReorderLevel { get; set; }

        public bool? IsActive { get; set; }
    }

    public class ProductResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string SubCategory { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string HSNCode { get; set; } = string.Empty;
        public decimal GSTRate { get; set; }
        public decimal MinStockLevel { get; set; }
        public decimal MaxStockLevel { get; set; }
        public decimal ReorderLevel { get; set; }
        public decimal CurrentStock { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class ProductListResponse
    {
        public List<ProductResponse> Products { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class ProductSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string SubCategory { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "Name";
        public string SortOrder { get; set; } = "asc";
    }

    public class CreatePurchaseOrderRequest
    {
        [Required]
        public string VendorId { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public DateTime? ExpectedDeliveryDate { get; set; }

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;

        public List<CreatePurchaseOrderItemRequest> Items { get; set; } = new();
    }

    public class CreatePurchaseOrderItemRequest
    {
        [Required]
        public string ProductId { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;

        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal DiscountAmount { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal TaxAmount { get; set; } = 0;
    }

    public class UpdatePurchaseOrderRequest
    {
        [Required]
        public string PurchaseOrderId { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty; // Draft, Sent, Confirmed, Received, Cancelled

        public DateTime? ExpectedDeliveryDate { get; set; }

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;
    }

    public class ReceivePurchaseOrderRequest
    {
        [Required]
        public string PurchaseOrderId { get; set; } = string.Empty;

        public DateTime ReceivedDate { get; set; } = DateTime.UtcNow;

        public List<ReceivePurchaseOrderItemRequest> Items { get; set; } = new();
    }

    public class ReceivePurchaseOrderItemRequest
    {
        [Required]
        public string PurchaseOrderItemId { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        public int ReceivedQuantity { get; set; }

        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal DiscountAmount { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal TaxAmount { get; set; } = 0;
    }

    public class CreateStockAdjustmentRequest
    {
        [Required]
        public string ProductId { get; set; } = string.Empty;

        [Required]
        public string AdjustmentType { get; set; } = string.Empty; // In, Out, Damage, Expired, Theft, Correction

        [Required]
        public decimal Quantity { get; set; }

        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;

        public string ReferenceNumber { get; set; } = string.Empty;
    }

    public class CreateStockTransferRequest
    {
        [Required]
        public string FromWarehouseId { get; set; } = string.Empty;

        [Required]
        public string ToWarehouseId { get; set; } = string.Empty;

        [Required]
        public string ProductId { get; set; } = string.Empty;

        [Required]
        public decimal Quantity { get; set; }

        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;
    }

    public class ProductResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string SubCategory { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty.
        public string HSNCode { get; set; } = string.Empty.
        public decimal GSTRate { get; set; }.
        public decimal MinStockLevel { get; set; }.
        public decimal MaxStockLevel { get; set; }.
        public decimal ReorderLevel { get; set; }.
        public decimal CurrentStock { get; set; }.
        public bool IsActive { get; set; }.
        public DateTime CreatedAt { get; set; }.
        public string CreatedBy { get; set; } = string.Empty.
    }

    public class ProductListResponse
    {
        public List<ProductResponse> Products { get; set; } = new().
        public int TotalCount { get; set; }.
        public int PageNumber { get; set; }.
        public int PageSize { get; set; }.
        public int TotalPages { get; set; }.
    }

    public class ProductSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty.
        public string Category { get; set; } = string.Empty.
        public string SubCategory { get; set; } = string.Empty.
        public string Manufacturer { get; set; } = string.Empty.
        public bool? IsActive { get; set; }.
        public int PageNumber { get; set; } = 1.
        public int PageSize { get; set; } = 20.
        public string SortBy { get; set; } = "Name".
        public string SortOrder { get; set; } = "asc".
    }

    public class PurchaseOrderResponse
    {
        public string Id { get; set; } = string.Empty.
        public string VendorId { get; set; } = string.Empty.
        public string VendorName { get; set; } = string.Empty.
        public string PONumber { get; set; } = string.Empty.
        public DateTime OrderDate { get; set; }.
        public DateTime? ExpectedDeliveryDate { get; set; }.
        public string Status { get; set; } = string.Empty.
        public decimal TotalAmount { get; set; }.
        public List<PurchaseOrderItemResponse> Items { get; set; } = new().
        public DateTime CreatedAt { get; set; }.
        public string CreatedBy { get; set; } = string.Empty.
    }

    public class PurchaseOrderItemResponse
    {
        public string Id { get; set; } = string.Empty.
        public string PurchaseOrderId { get; set; } = string.Empty.
        public string ProductId { get; set; } = string.Empty.
        public string ProductName { get; set; } = string.Empty.
        public int Quantity { get; set; }.
        public decimal UnitPrice { get; set; }.
        public decimal DiscountAmount { get; set; }.
        public decimal TaxAmount { get; set; }.
        public decimal TotalAmount { get; set; }.
        public int ReceivedQuantity { get; set; }.
    }

    public class PurchaseOrderListResponse
    {
        public List<PurchaseOrderResponse> PurchaseOrders { get; set; } = new().
        public int TotalCount { get; set; }.
        public int PageNumber { get; set; }.
        public int PageSize { get; set; }.
        public int TotalPages { get; set; }.
    }

    public class PurchaseOrderSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty.
        public string VendorId { get; set; } = string.Empty.
        public string PONumber { get; set; } = string.Empty.
        public DateTime? OrderDateFrom { get; set; }.
        public DateTime? OrderDateTo { get; set; }.
        public string Status { get; set; } = string.Empty.
        public int PageNumber { get; set; } = 1.
        public int PageSize { get; set; } = 20.
        public string SortBy { get; set; } = "OrderDate".
        public string SortOrder { get; set; } = "desc".
    }

    public class StockAdjustmentResponse
    {
        public string Id { get; set; } = string.Empty.
        public string ProductId { get; set; } = string.Empty.
        public string ProductName { get; set; } = string.Empty.
        public string AdjustmentType { get; set; } = string.Empty.
        public decimal Quantity { get; set; }.
        public string Reason { get; set; } = string.Empty.
        public string ReferenceNumber { get; set; } = string.Empty.
        public DateTime CreatedAt { get; set; }.
        public string CreatedBy { get; set; } = string.Empty.
    }

    public class StockAdjustmentListResponse
    {
        public List<StockAdjustmentResponse> Adjustments { get; set; } = new().
        public int TotalCount { get; set; }.
        public int PageNumber { get; set; }.
        public int PageSize { get; set; }.
        public int TotalPages { get; set; }.
    }

    public class StockTransferResponse
    {
        public string Id { get; set; } = string.Empty.
        public string FromWarehouseId { get; set; } = string.Empty.
        public string FromWarehouseName { get; set; } = string.Empty.
        public string ToWarehouseId { get; set; } = string.Empty.
        public string ToWarehouseName { get; set; } = string.Empty.
        public string ProductId { get; set; } = string.Empty.
        public string ProductName { get; set; } = string.Empty.
        public decimal Quantity { get; set; }.
        public string Reason { get; set; } = string.Empty.
        public string Status { get; set; } = string.Empty. // Pending, InTransit, Received, Cancelled.
        public DateTime CreatedAt { get; set; }.
        public string CreatedBy { get; set; } = string.Empty.
    }

    public class StockTransferListResponse
    {
        public List<StockTransferResponse> Transfers { get; set; } = new().
        public int TotalCount { get; set; }.
        public int PageNumber { get; set; }.
        public int PageSize { get; set; }.
        public int TotalPages { get; set; }.
    }

    public class StockReportResponse
    {
        public List<StockReportItemResponse> Items { get; set; } = new().
        public decimal TotalStockValue { get; set; }.
        public int LowStockCount { get; set; }.
        public int OutOfStockCount { get; set; }.
    }

    public class StockReportItemResponse
    {
        public string ProductId { get; set; } = string.Empty.
        public string ProductName { get; set; } = string.Empty.
        public string Category { get; set; } = string.Empty.
        public string Unit { get; set; } = string.Empty.
        public decimal CurrentStock { get; set; }.
        public decimal MinStockLevel { get; set; }.
        public decimal ReorderLevel { get; set; }.
        public decimal StockValue { get; set; }.
        public string Status { get; set; } = string.Empty. // Normal, Low, Critical, Overstock.
    }

    public class VendorResponse
    {
        public string Id { get; set; } = string.Empty.
        public string Name { get; set; } = string.Empty.
        public string ContactPerson { get; set; } = string.Empty.
        public string Email { get; set; } = string.Empty.
        public string Phone { get; set; } = string.Empty.
        public string Address { get; set; } = string.Empty.
        public string GSTNumber { get; set; } = string.Empty.
        public bool IsActive { get; set; } = true.
    }

    public class VendorListResponse
    {
        public List<VendorResponse> Vendors { get; set; } = new().
        public int TotalCount { get; set; }.
        public int PageNumber { get; set; }.
        public int PageSize { get; set; }.
        public int TotalPages { get; set; }.
    }

    public class CreateVendorRequest
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty.

        [MaxLength(100)]
        public string ContactPerson { get; set; } = string.Empty.

        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty.

        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty.

        [MaxLength(500)]
        public string Address { get; set; } = string.Empty.

        [MaxLength(15)]
        public string GSTNumber { get; set; } = string.Empty.

        public bool IsActive { get; set; } = true.
    }

    public class VendorSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty.
        public bool? IsActive { get; set; }.
        public int PageNumber { get; set; } = 1.
        public int PageSize { get; set; } = 20.
        public string SortBy { get; set; } = "Name".
        public string SortOrder { get; set; } = "asc".
    }
}