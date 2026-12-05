using MediCore.Application.Common.Interfaces;
using MediCore.Application.Features.OPD.DTOs;
using MediCore.Application.Features.OPD.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IApplicationDbContext _context;
        public AppointmentService(IApplicationDbContext context) { _context = context; }

        public async Task<AppointmentResponse> CreateAppointmentAsync(CreateAppointmentRequest request)
        {
            var appointment = new Appointment
            {
                PatientId = Guid.Parse(request.PatientId),
                DoctorId = Guid.Parse(request.DoctorId),
                DepartmentId = Guid.Parse(request.DepartmentId),
                AppointmentDate = request.AppointmentDate,
                Status = "Scheduled",
                Priority = request.Priority,
                CreatedAt = DateTime.UtcNow
            };
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();
            return await GetAppointmentByIdAsync(appointment.Id.ToString()) ?? throw new InvalidOperationException("Failed to create appointment");
        }

        public async Task<AppointmentResponse?> GetAppointmentByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var appt = await _context.Appointments.Include(a => a.Patient).Include(a => a.Doctor).Include(a => a.Department).FirstOrDefaultAsync(a => a.Id == guid);
            if (appt == null) return null;
            return MapToResponse(appt);
        }

        public async Task<AppointmentResponse?> UpdateAppointmentAsync(string id, UpdateAppointmentRequest request)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var appt = await _context.Appointments.FirstOrDefaultAsync(a => a.Id == guid);
            if (appt == null) return null;
            if (!string.IsNullOrWhiteSpace(request.Status)) appt.Status = request.Status;
            if (!string.IsNullOrWhiteSpace(request.Priority)) appt.Priority = request.Priority;
            await _context.SaveChangesAsync();
            return await GetAppointmentByIdAsync(id);
        }

        public async Task<bool> DeleteAppointmentAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return false;
            var appt = await _context.Appointments.FirstOrDefaultAsync(a => a.Id == guid);
            if (appt == null) return false;
            _context.Appointments.Remove(appt);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<AppointmentListResponse> GetAppointmentsAsync(AppointmentSearchRequest request)
        {
            var query = _context.Appointments.Include(a => a.Patient).Include(a => a.Doctor).Include(a => a.Department).AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.Status))
                query = query.Where(a => a.Status == request.Status);
            if (!string.IsNullOrWhiteSpace(request.DoctorId) && Guid.TryParse(request.DoctorId, out var did))
                query = query.Where(a => a.DoctorId == did);
            var total = await query.CountAsync();
            var items = await query.Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize).ToListAsync();
            return new AppointmentListResponse
            {
                Appointments = items.Select(MapToResponse).ToList(),
                TotalCount = total
            };
        }

        private static AppointmentResponse MapToResponse(Appointment a)
        {
            return new AppointmentResponse
            {
                Id = a.Id.ToString(),
                PatientId = a.PatientId.ToString(),
                PatientName = a.Patient != null ? $"{a.Patient.FirstName} {a.Patient.LastName}" : string.Empty,
                DoctorId = a.DoctorId.ToString(),
                DoctorName = a.Doctor != null ? $"{a.Doctor.FirstName} {a.Doctor.LastName}" : string.Empty,
                DepartmentId = a.DepartmentId.ToString(),
                DepartmentName = a.Department != null ? a.Department.Name : string.Empty,
                AppointmentDate = a.AppointmentDate,
                Status = a.Status,
                Priority = a.Priority,
                CreatedAt = a.CreatedAt
            };
        }
    }
}
