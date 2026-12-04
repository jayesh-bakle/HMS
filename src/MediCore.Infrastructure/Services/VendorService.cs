using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Services
{
    public class VendorService : IVendorService
    {
        private readonly IApplicationDbContext _context;

        public VendorService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateVendorAsync(CreateVendorRequest request)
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
                CreatedBy = Guid.Empty,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = Guid.Empty
            };

            _context.Vendors.Add(vendor);
            await _context.SaveChangesAsync();

            return vendor.Id.ToString();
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
    }
}
