using MediCore.Application.Common.Interfaces;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Services
{
    public class LabOrderService : ILabOrderService
    {
        private readonly IApplicationDbContext _context;
        public LabOrderService(IApplicationDbContext context) { _context = context; }

        public async Task<LabOrderResponse> CreateLabOrderAsync(CreateLabOrderRequest request)
        {
            var order = new LabOrder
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
            _context.LabOrders.Add(order);
            await _context.SaveChangesAsync();
            return MapToResponse(order);
        }

        public async Task<LabOrderResponse?> GetLabOrderByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var order = await _context.LabOrders.Include(o => o.Patient).Include(o => o.Doctor).FirstOrDefaultAsync(o => o.Id == guid);
            if (order == null) return null;
            return MapToResponse(order);
        }

        public async Task<bool> DeleteLabOrderAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return false;
            var order = await _context.LabOrders.FirstOrDefaultAsync(o => o.Id == guid);
            if (order == null) return false;
            _context.LabOrders.Remove(order);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<LabOrderListResponse> GetLabOrdersAsync(string? status = null, int pageNumber = 1, int pageSize = 20)
        {
            var query = _context.LabOrders.Include(o => o.Patient).Include(o => o.Doctor).AsQueryable();
            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(o => o.Status == status);
            var total = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return new LabOrderListResponse
            {
                LabOrders = items.Select(MapToResponse).ToList(),
                TotalCount = total
            };
        }

        private static LabOrderResponse MapToResponse(LabOrder o)
        {
            return new LabOrderResponse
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
