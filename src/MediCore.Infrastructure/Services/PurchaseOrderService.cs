using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Services
{
    public class PurchaseOrderService : IPurchaseOrderService
    {
        private readonly IApplicationDbContext _context;

        public PurchaseOrderService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreatePurchaseOrderAsync(CreatePurchaseOrderRequest request)
        {
            if (!Guid.TryParse(request.VendorId, out var vendorGuid))
                throw new ArgumentException("Invalid vendor ID");

            var vendor = await _context.Vendors.FindAsync(Guid.Parse(request.VendorId));
            if (vendor == null)
                throw new ArgumentException("Vendor not found");

            var purchaseOrder = new PurchaseOrder
            {
                Id = Guid.NewGuid(),
                VendorId = Guid.Parse(request.VendorId),
                OrderDate = request.OrderDate,
                ExpectedDeliveryDate = request.ExpectedDeliveryDate,
                Status = "Draft",
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty
            };

            if (request.Items != null)
            {
                foreach (var item in request.Items)
                {
                    if (!Guid.TryParse(item.ProductId, out var productGuid))
                        continue;

                    var product = await _context.Products.FindAsync(Guid.Parse(item.ProductId));
                    if (product == null)
                        continue;

                    var item = new PurchaseOrderItem
                    {
                        Id = Guid.NewGuid(),
                        PurchaseOrderId = purchaseOrder.Id,
                        ProductId = Guid.Parse(item.ProductId),
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        DiscountAmount = item.DiscountAmount,
                        TaxAmount = item.TaxAmount,
                        TotalAmount = (item.UnitPrice * item.Quantity) - item.DiscountAmount + item.TaxAmount
                    };
                    purchaseOrder.PurchaseOrderItems.Add(item);
                }
            }

            // Calculate totals
            purchaseOrder.SubTotal = purchaseOrder.PurchaseOrderItems.Sum(i => i.UnitPrice * i.Quantity);
            purchaseOrder.DiscountAmount = purchaseOrder.PurchaseOrderItems.Sum(i => i.DiscountAmount);
            purchaseOrder.TaxAmount = purchaseOrder.PurchaseOrderItems.Sum(i => i.TaxAmount);
            purchaseOrder.TotalAmount = purchaseOrder.SubTotal + purchaseOrder.TaxAmount - purchaseOrder.DiscountAmount;

            _context.PurchaseOrders.Add(purchaseOrder);
            await _context.SaveChangesAsync();

            return purchaseOrder.Id.ToString();
        }

        public async Task<bool> UpdatePurchaseOrderAsync(UpdatePurchaseOrderRequest request)
        {
            if (!Guid.TryParse(request.PurchaseOrderId, out var poGuid))
                return false;

            var purchaseOrder = await _context.PurchaseOrders.FindAsync(Guid.Parse(request.PurchaseOrderId));
            if (purchaseOrder == null)
                return false;

            if (!string.IsNullOrEmpty(request.Status))
                purchaseOrder.Status = request.Status;

            if (request.ExpectedDeliveryDate.HasValue)
                purchaseOrder.ExpectedDeliveryDate = request.ExpectedDeliveryDate.Value;

            if (!string.IsNullOrEmpty(request.Notes))
                purchaseOrder.Notes = request.Notes;

            purchaseOrder.UpdatedAt = DateTime.UtcNow;
            purchaseOrder.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ReceivePurchaseOrderAsync(ReceivePurchaseOrderRequest request)
        {
            if (!Guid.TryParse(request.PurchaseOrderId, out var poGuid))
                return false;

            var purchaseOrder = await _context.PurchaseOrders
                .Include(po => po.PurchaseOrderItems)
                .FirstOrDefaultAsync(po => po.Id == Guid.Parse(request.PurchaseOrderId));

            if (purchaseOrder == null)
                return false;

            foreach (var item in request.Items)
            {
                if (!Guid.TryParse(item.PurchaseOrderItemId, out var poiGuid))
                    continue;

                var poItem = purchaseOrder.PurchaseOrderItems.FirstOrDefault(i => i.Id == Guid.Parse(item.PurchaseOrderItemId));
                if (poItem == null)
                    continue;

                // Update received quantity
                poItem.ReceivedQuantity += item.ReceivedQuantity;

                // Update stock
                var product = await _context.Products.FindAsync(poItem.ProductId);
                if (product != null)
                {
                    product.CurrentStock += item.ReceivedQuantity;
                    product.UpdatedAt = DateTime.UtcNow;
                    product.UpdatedBy = Guid.Empty;
                }
            }

            purchaseOrder.Status = "Received";
            purchaseOrder.UpdatedAt = DateTime.UtcNow;
            purchaseOrder.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PurchaseOrderResponse> GetPurchaseOrderByIdAsync(string purchaseOrderId)
        {
            if (!Guid.TryParse(purchaseOrderId, out var poGuid))
                return null;

            var purchaseOrder = await _context.PurchaseOrders
                .Include(po => po.PurchaseOrderItems)
                    .ThenInclude(poi => poi.Product)
                .Include(po => po.Vendor)
                .FirstOrDefaultAsync(po => po.Id == Guid.Parse(purchaseOrderId));

            if (purchaseOrder == null)
                return null;

            return MapToPurchaseOrderResponse(purchaseOrder);
        }

        public async Task<PurchaseOrderListResponse> GetPurchaseOrderListAsync(PurchaseOrderSearchRequest request)
        {
            var query = _context.PurchaseOrders
                .Include(po => po.Vendor)
                .Include(po => po.PurchaseOrderItems)
                    .ThenInclude(poi => poi.Product)
                .Where(po => po.Status != "Deleted");

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(po => po.PONumber.Contains(request.SearchTerm) || po.Vendor.Name.Contains(request.SearchTerm));

            if (!string.IsNullOrEmpty(request.VendorId))
                query = query.Where(po => po.VendorId == Guid.Parse(request.VendorId));

            if (!string.IsNullOrEmpty(request.Status))
                query = query.Where(po => po.Status == request.Status);

            if (request.OrderDateFrom.HasValue)
                query = query.Where(po => po.OrderDate >= request.OrderDateFrom.Value);

            if (request.OrderDateTo.HasValue)
                query = query.Where(po => po.OrderDate <= request.OrderDateTo.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var purchaseOrders = await query
                .OrderByDescending(po => po.OrderDate)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(po => MapToPurchaseOrderResponse(po))
                .ToListAsync();

            return new PurchaseOrderListResponse
            {
                PurchaseOrders = purchaseOrders,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        private PurchaseOrderResponse MapToPurchaseOrderResponse(PurchaseOrder purchaseOrder)
        {
            return new PurchaseOrderResponse
            {
                Id = purchaseOrder.Id.ToString(),
                VendorId = purchaseOrder.VendorId.ToString(),
                VendorName = purchaseOrder.Vendor?.Name ?? string.Empty,
                PONumber = purchaseOrder.PONumber,
                OrderDate = purchaseOrder.OrderDate,
                ExpectedDeliveryDate = purchaseOrder.ExpectedDeliveryDate,
                Status = purchaseOrder.Status,
                SubTotal = purchaseOrder.SubTotal,
                DiscountAmount = purchaseOrder.DiscountAmount,
                TaxAmount = purchaseOrder.TaxAmount,
                TotalAmount = purchaseOrder.TotalAmount,
                Notes = purchaseOrder.Notes,
                Status = purchaseOrder.Status,
                CreatedAt = purchaseOrder.CreatedAt,
                CreatedBy = purchaseOrder.CreatedBy.ToString(),
                UpdatedAt = purchaseOrder.UpdatedAt,
                UpdatedBy = purchaseOrder.UpdatedBy?.ToString(),
                Items = purchaseOrder.PurchaseOrderItems?.Select(i => new PurchaseOrderItemResponse
                {
                    Id = i.Id.ToString(),
                    PurchaseOrderId = i.PurchaseOrderId.ToString(),
                    ProductId = i.ProductId.ToString(),
                    ProductName = i.Product?.Name ?? string.Empty,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    DiscountAmount = i.DiscountAmount,
                    TaxAmount = i.TaxAmount,
                    TotalAmount = i.TotalAmount
                }).ToList() ?? new List<PurchaseOrderItemResponse>()
            };
        }
    }
}
