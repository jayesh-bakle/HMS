using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Services
{
    public class StockService : IStockService
    {
        private readonly IApplicationDbContext _context;

        public StockService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateStockAdjustmentAsync(CreateStockAdjustmentRequest request)
        {
            if (!Guid.TryParse(request.ProductId, out var productGuid))
                throw new ArgumentException("Invalid product ID");

            var product = await _context.Products.FindAsync(Guid.Parse(request.ProductId));
            if (product == null)
                throw new ArgumentException("Product not found");

            var adjustment = new StockAdjustment
            {
                Id = Guid.NewGuid(),
                ProductId = Guid.Parse(request.ProductId),
                AdjustmentType = request.AdjustmentType,
                Quantity = request.Quantity,
                Reason = request.Reason,
                ReferenceNumber = request.ReferenceNumber,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty, // TODO: Get from current user context
                Status = "Completed"
            };

            _context.StockAdjustments.Add(adjustment);

            // Update product stock
            var product = await _context.Products.FindAsync(Guid.Parse(request.ProductId));
            if (product != null)
            {
                if (request.AdjustmentType == "In" || request.AdjustmentType == "Correction")
                {
                    product.CurrentStock += request.Quantity;
                }
                else if (request.AdjustmentType == "Out" || request.AdjustmentType == "Damage" || 
                         request.AdjustmentType == "Expired" || request.AdjustmentType == "Theft")
                {
                    product.CurrentStock -= Math.Abs(request.Quantity);
                }

                product.UpdatedAt = DateTime.UtcNow;
                product.UpdatedBy = Guid.Empty;
            }

            _context.StockAdjustments.Add(adjustment);
            await _context.SaveChangesAsync();

            return adjustment.Id.ToString();
        }

        public async Task<string> CreateStockTransferAsync(CreateStockTransferRequest request)
        {
            if (!Guid.TryParse(request.FromWarehouseId, out var fromWarehouseGuid))
                throw new ArgumentException("Invalid from warehouse ID");

            if (!Guid.TryParse(request.ToWarehouseId, out var toWarehouseGuid))
                throw new ArgumentException("Invalid to warehouse ID");

            if (!Guid.TryParse(request.ProductId, out var productGuid))
                throw new ArgumentException("Invalid product ID");

            // Check stock availability in source warehouse
            var stock = await _context.WarehouseStocks
                .FirstOrDefaultAsync(s => s.WarehouseId == Guid.Parse(request.FromWarehouseId) && s.ProductId == Guid.Parse(request.ProductId));

            if (stock == null || stock.CurrentStock < request.Quantity)
                throw new InvalidOperationException("Insufficient stock in source warehouse");

            var transfer = new StockTransfer
            {
                Id = Guid.NewGuid(),
                FromWarehouseId = Guid.Parse(request.FromWarehouseId),
                ToWarehouseId = Guid.Parse(request.ToWarehouseId),
                ProductId = Guid.Parse(request.ProductId),
                Quantity = request.Quantity,
                Reason = request.Reason,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty
            };

            _context.StockTransfers.Add(transfer);
            await _context.SaveChangesAsync();

            return transfer.Id.ToString();
        }

        public async Task<bool> ReceiveStockTransferAsync(string transferId, int receivedQuantity)
        {
            if (!Guid.TryParse(transferId, out var transferGuid))
                return false;

            var transfer = await _context.StockTransfers.FindAsync(Guid.Parse(transferId));
            if (transfer == null)
                return false;

            if (transfer.Status != "Pending")
                return false;

            // Update source warehouse stock
            var fromStock = await _context.WarehouseStocks
                .FirstOrDefaultAsync(s => s.WarehouseId == transfer.FromWarehouseId && s.ProductId == transfer.ProductId);

            if (fromStock != null)
            {
                fromStock.CurrentStock -= Math.Min(transfer.Quantity, receivedQuantity);
                if (fromStock.CurrentStock < 0) fromStock.CurrentStock = 0;
            }

            // Update destination warehouse stock
            var toStock = await _context.WarehouseStocks
                .FirstOrDefaultAsync(s => s.WarehouseId == transfer.ToWarehouseId && s.ProductId == transfer.ProductId);

            if (toStock == null)
            {
                var product = await _context.Products.FindAsync(transfer.ProductId);
                var toWarehouse = await _context.Warehouses.FindAsync(transfer.ToWarehouseId);
                
                var newStock = new WarehouseStock
                {
                    Id = Guid.NewGuid(),
                    WarehouseId = transfer.ToWarehouseId,
                    ProductId = transfer.ProductId,
                    CurrentStock = Math.Min(transfer.Quantity, receivedQuantity),
                    MinStockLevel = 0,
                    MaxStockLevel = 0,
                    ReorderLevel = 0
                };
                _context.WarehouseStocks.Add(toStock);
            }
            else
            {
                toStock.CurrentStock += receivedQuantity;
            }

            // Update transfer
            transfer.Status = "Completed";
            transfer.ReceivedQuantity = receivedQuantity;
            transfer.ReceivedAt = DateTime.UtcNow;
            transfer.ReceivedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<StockAdjustmentResponse> CreateStockAdjustmentAsync(CreateStockAdjustmentRequest request)
        {
            if (!Guid.TryParse(request.ProductId, out var productGuid))
                throw new ArgumentException("Invalid product ID");

            var product = await _context.Products.FindAsync(Guid.Parse(request.ProductId));
            if (product == null)
                throw new ArgumentException("Product not found");

            var adjustment = new StockAdjustment
            {
                Id = Guid.NewGuid(),
                ProductId = Guid.Parse(request.ProductId),
                AdjustmentType = request.AdjustmentType,
                Quantity = request.Quantity,
                Reason = request.Reason,
                ReferenceNumber = request.ReferenceNumber,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty,
                Status = "Completed"
            };

            _context.StockAdjustments.Add(adjustment);

            // Update product stock
            var product = await _context.Products.FindAsync(Guid.Parse(request.ProductId));
            if (product != null)
            {
                if (request.AdjustmentType == "In" || request.AdjustmentType == "Correction")
                {
                    product.CurrentStock += request.Quantity;
                }
                else if (request.AdjustmentType == "Out" || request.AdjustmentType == "Damage" || 
                         request.AdjustmentType == "Expired" || request.AdjustmentType == "Theft")
                {
                    product.CurrentStock -= Math.Abs(request.Quantity);
                }

                product.UpdatedAt = DateTime.UtcNow;
                product.UpdatedBy = Guid.Empty;
            }

            _context.StockAdjustments.Add(adjustment);
            await _context.SaveChangesAsync();

            return new StockAdjustmentResponse
            {
                Id = adjustment.Id.ToString(),
                ProductId = adjustment.ProductId.ToString(),
                AdjustmentType = adjustment.AdjustmentType,
                Quantity = adjustment.Quantity,
                Reason = adjustment.Reason,
                ReferenceNumber = adjustment.ReferenceNumber,
                CreatedAt = adjustment.CreatedAt,
                CreatedBy = adjustment.CreatedBy.ToString(),
                Status = adjustment.Status
            };
        }

        public async Task<StockAdjustmentListResponse> GetStockAdjustmentListAsync(StockAdjustmentSearchRequest request)
        {
            var query = _context.StockAdjustments.AsQueryable();

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(s => s.ReferenceNumber.Contains(request.SearchTerm) || 
                                        s.Reason.Contains(request.SearchTerm));

            if (!string.IsNullOrEmpty(request.ProductId))
                query = query.Where(s => s.ProductId == Guid.Parse(request.ProductId));

            if (!string.IsNullOrEmpty(request.AdjustmentType))
                query = query.Where(s => s.AdjustmentType == request.AdjustmentType);

            if (request.DateFrom.HasValue)
                query = query.Where(s => s.CreatedAt >= request.DateFrom.Value);

            if (request.DateTo.HasValue)
                query = query.Where(s => s.CreatedAt <= request.DateTo.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var adjustments = await query
                .OrderByDescending(s => s.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(s => new StockAdjustmentResponse
                {
                    Id = s.Id.ToString(),
                    ProductId = s.ProductId.ToString(),
                    AdjustmentType = s.AdjustmentType,
                    Quantity = s.Quantity,
                    Reason = s.Reason,
                    ReferenceNumber = s.ReferenceNumber,
                    CreatedAt = s.CreatedAt,
                    CreatedBy = s.CreatedBy.ToString(),
                    Status = s.Status
                })
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return new StockAdjustmentListResponse
            {
                Adjustments = adjustments,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<StockTransferListResponse> GetStockTransferListAsync(StockTransferSearchRequest request)
        {
            var query = _context.StockTransfers.AsQueryable();

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(s => s.Reason.Contains(request.SearchTerm));

            if (!string.IsNullOrEmpty(request.FromWarehouseId))
                query = query.Where(s => s.FromWarehouseId == Guid.Parse(request.FromWarehouseId));

            if (!string.IsNullOrEmpty(request.ToWarehouseId))
                query = query.Where(s => s.ToWarehouseId == Guid.Parse(request.ToWarehouseId));

            if (!string.IsNullOrEmpty(request.ProductId))
                query = query.Where(s => s.ProductId == Guid.Parse(request.ProductId));

            if (!string.IsNullOrEmpty(request.Status))
                query = query.Where(s => s.Status == request.Status);

            if (request.DateFrom.HasValue)
                query = query.Where(s => s.CreatedAt >= request.DateFrom.Value);

            if (request.DateTo.HasValue)
                query = query.Where(s => s.CreatedAt <= request.DateTo.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var transfers = await query
                .OrderByDescending(s => s.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(s => new StockTransferResponse
                {
                    Id = s.Id.ToString(),
                    FromWarehouseId = s.FromWarehouseId.ToString(),
                    ToWarehouseId = s.ToWarehouseId.ToString(),
                    ProductId = s.ProductId.ToString(),
                    Quantity = s.Quantity,
                    Reason = s.Reason,
                    Status = s.Status,
                    CreatedAt = s.CreatedAt,
                    ReceivedAt = s.ReceivedAt,
                    ReceivedQuantity = s.ReceivedQuantity
                })
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return new StockTransferListResponse
            {
                Transfers = transfers,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<VendorResponse> CreateVendorAsync(CreateVendorRequest request)
        {
            var vendor = new Vendor
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                ContactPerson = request.ContactPerson,
                Email = request.Email,
                Phone = request.Phone,
                Address = request.Address,
                GSTNumber = request.GSTNumber,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty
            };

            _context.Vendors.Add(vendor);
            await _context.SaveChangesAsync();

            return new VendorResponse
            {
                Id = vendor.Id.ToString(),
                Name = vendor.Name,
                ContactPerson = vendor.ContactPerson,
                Email = vendor.Email,
                Phone = vendor.Phone,
                Address = vendor.Address,
                GSTNumber = vendor.GSTNumber,
                IsActive = vendor.IsActive
            };
        }

        public async Task<bool> UpdateVendorAsync(UpdateVendorRequest request)
        {
            if (!Guid.TryParse(request.VendorId, out var vendorGuid))
                return false;

            var vendor = await _context.Vendors.FindAsync(Guid.Parse(request.VendorId));
            if (vendor == null)
                return false;

            if (!string.IsNullOrEmpty(request.Name))
                vendor.Name = request.Name;

            if (!string.IsNullOrEmpty(request.ContactPerson))
                vendor.ContactPerson = request.ContactPerson;

            if (!string.IsNullOrEmpty(request.Email))
                vendor.Email = request.Email;

            if (!string.IsNullOrEmpty(request.Phone))
                vendor.Phone = request.Phone;

            if (!string.IsNullOrEmpty(request.Address))
                vendor.Address = request.Address;

            if (!string.IsNullOrEmpty(request.GSTNumber))
                vendor.GSTNumber = request.GSTNumber;

            if (request.IsActive.HasValue)
                vendor.IsActive = request.IsActive.Value;

            vendor.UpdatedAt = DateTime.UtcNow;
            vendor.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteVendorAsync(string vendorId)
        {
            if (!Guid.TryParse(vendorId, out var vendorGuid))
                return false;

            var vendor = await _context.Vendors.FindAsync(Guid.Parse(vendorId));
            if (vendor == null)
                return false;

            vendor.IsActive = false;
            vendor.UpdatedAt = DateTime.UtcNow;
            vendor.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<VendorResponse> GetVendorByIdAsync(string vendorId)
        {
            if (!Guid.TryParse(vendorId, out var vendorGuid))
                return null;

            var vendor = await _context.Vendors.FindAsync(Guid.Parse(vendorId));
            if (vendor == null)
                return null;

            return new VendorResponse
            {
                Id = vendor.Id.ToString(),
                Name = vendor.Name,
                ContactPerson = vendor.ContactPerson,
                Email = vendor.Email,
                Phone = vendor.Phone,
                Address = vendor.Address,
                GSTNumber = vendor.GSTNumber,
                IsActive = vendor.IsActive
            };
        }

        public async Task<VendorListResponse> GetVendorListAsync(VendorSearchRequest request)
        {
            var query = _context.Vendors.AsQueryable();

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(v => v.Name.Contains(request.SearchTerm) || 
                                        v.ContactPerson.Contains(request.SearchTerm) ||
                                        v.Email.Contains(request.SearchTerm));

            if (request.IsActive.HasValue)
                query = query.Where(v => v.IsActive == request.IsActive.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var vendors = await query
                .OrderBy(v => v.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(v => new VendorResponse
                {
                    Id = v.Id.ToString(),
                    Name = v.Name,
                    ContactPerson = v.ContactPerson,
                    Email = v.Email,
                    Phone = v.Phone,
                    Address = v.Address,
                    GSTNumber = v.GSTNumber,
                    IsActive = v.IsActive
                })
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return new VendorListResponse
            {
                Vendors = vendors,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<bool> IsBedAvailableAsync(string bedId)
        {
            if (!Guid.TryParse(bedId, out var bedGuid))
                return false;

            var bed = await _context.Beds.FindAsync(Guid.Parse(bedId));
            return bed != null && bed.BedStatus == "Available";
        }

        public async Task<bool> IsWardAvailableAsync(string wardId)
        {
            if (!Guid.TryParse(wardId, out var wardGuid))
                return false;

            var ward = await _context.Wards.FindAsync(Guid.Parse(wardId));
            return ward != null && ward.AvailableBeds > 0;
        }
    }
}
