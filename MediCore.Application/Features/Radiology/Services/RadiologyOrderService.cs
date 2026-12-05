using MediCore.Application.Common.Interfaces;
using MediCore.Application.Features.Radiology.DTOs;
using MediCore.Application.Features.Radiology.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Radiology.Services
{
    public class RadiologyOrderService : IRadiologyOrderService
    {
        private readonly IApplicationDbContext _context;
        public RadiologyOrderService(IApplicationDbContext context) { _context = context; }

        public async Task<RadiologyOrderResponse> CreateRadiologyOrderAsync(CreateRadiologyOrderRequest request)
        {
            var order = new RadiologyOrder
            {
                PatientId = Guid.Parse(request.PatientId),
                DoctorId = Guid.Parse(request.DoctorId),
                AppointmentId = string.IsNullOrWhiteSpace(request.AppointmentId) ? null : Guid.Parse(request.AppointmentId),
                OrderDate = request.OrderDate,
                Status = "Ordered",
                Priority = request.Priority,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow
            };
            _context.RadiologyOrders.Add(order);
            await _context.SaveChangesAsync();
            return MapToResponse(order);
        }

        public async Task<RadiologyOrderResponse?> GetRadiologyOrderByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var order = await _context.RadiologyOrders.Include(o => o.Patient).Include(o => o.Doctor).FirstOrDefaultAsync(o => o.Id == guid);
            if (order == null) return null;
            return MapToResponse(order);
        }

        public async Task<bool> DeleteRadiologyOrderAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return false;
            var order = await _context.RadiologyOrders.FirstOrDefaultAsync(o => o.Id == guid);
            if (order == null) return false;
            _context.RadiologyOrders.Remove(order);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<RadiologyOrderListResponse> GetRadiologyOrdersAsync(string? status = null, int pageNumber = 1, int pageSize = 20)
        {
            var query = _context.RadiologyOrders.Include(o => o.Patient).Include(o => o.Doctor).AsQueryable();
            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(o => o.Status == status);
            var total = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return new RadiologyOrderListResponse
            {
                RadiologyOrders = items.Select(MapToResponse).ToList(),
                TotalCount = total
            };
        }

        private static RadiologyOrderResponse MapToResponse(RadiologyOrder o)
        {
            return new RadiologyOrderResponse
            {
                Id = o.Id.ToString(),
                PatientId = o.PatientId.ToString(),
                PatientName = o.Patient != null ? $"{o.Patient.FirstName} {o.Patient.LastName}" : string.Empty,
                DoctorId = o.DoctorId.ToString(),
                DoctorName = o.Doctor != null ? $"{o.Doctor.FirstName} {o.Doctor.LastName}" : string.Empty,
                AppointmentId = o.AppointmentId?.ToString(),
                OrderDate = o.OrderDate,
                Status = o.Status,
                Priority = o.Priority,
                Notes = o.Notes,
                Items = new(),
                CreatedAt = o.CreatedAt
            };
        }
    }
}
