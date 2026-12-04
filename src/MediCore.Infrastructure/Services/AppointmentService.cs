using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IApplicationDbContext _context;

        public AppointmentService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateAppointmentAsync(CreateAppointmentRequest request)
        {
            // Validate patient exists
            if (!Guid.TryParse(request.PatientId, out var patientGuid))
                throw new ArgumentException("Invalid patient ID");

            var patient = await _context.Patients.FindAsync(Guid.Parse(request.PatientId));
            if (patient == null)
                throw new ArgumentException("Patient not found");

            // Validate doctor exists
            if (!Guid.TryParse(request.DoctorId, out var doctorGuid))
                throw new ArgumentException("Invalid doctor ID");

            var doctor = await _context.Doctors.FindAsync(Guid.Parse(request.DoctorId));
            if (doctor == null)
                throw new ArgumentException("Doctor not found");

            // Validate department
            if (!Guid.TryParse(request.DepartmentId, out var deptGuid))
                throw new ArgumentException("Invalid department ID");

            var department = await _context.Departments.FindAsync(Guid.Parse(request.DepartmentId));
            if (department == null)
                throw new ArgumentException("Department not found");

            // Check for time slot conflicts
            var appointmentDate = request.AppointmentDate;
            var appointmentEnd = appointmentDate.AddMinutes(30); // Default 30 min slot

            var conflictingAppointment = await _context.Appointments
                .AnyAsync(a => a.DoctorId == doctorGuid && 
                               a.AppointmentDate < appointmentEnd && 
                               a.AppointmentDate.AddMinutes(30) > appointmentDate &&
                               a.Status != "Cancelled");

            if (conflictingAppointment)
                throw new InvalidOperationException("Doctor has another appointment at this time");

            var appointment = new Appointment
            {
                Id = Guid.NewGuid(),
                PatientId = Guid.Parse(request.PatientId),
                DoctorId = Guid.Parse(request.DoctorId),
                DepartmentId = Guid.Parse(request.DepartmentId),
                AppointmentDate = request.AppointmentDate,
                Status = request.Status,
                Priority = request.Priority,
                Reason = request.Reason,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty, // TODO: Get from current user context
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = Guid.Empty
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return appointment.Id.ToString();
        }

        public async Task<bool> UpdateAppointmentAsync(UpdateAppointmentRequest request)
        {
            if (!Guid.TryParse(request.AppointmentId, out var appointmentGuid))
                return false;

            var appointment = await _context.Appointments.FindAsync(Guid.Parse(request.AppointmentId));
            if (appointment == null)
                return false;

            if (request.PatientId != null && Guid.TryParse(request.PatientId, out var patientGuid))
                appointment.PatientId = patientGuid;

            if (request.DoctorId != null && Guid.TryParse(request.DoctorId, out var doctorGuid))
                appointment.DoctorId = doctorGuid;

            if (request.DepartmentId != null && Guid.TryParse(request.DepartmentId, out var deptGuid))
                appointment.DepartmentId = deptGuid;

            if (request.AppointmentDate.HasValue)
                appointment.AppointmentDate = request.AppointmentDate.Value;

            if (!string.IsNullOrEmpty(request.Status))
                appointment.Status = request.Status;

            if (!string.IsNullOrEmpty(request.Priority))
                appointment.Priority = request.Priority;

            if (!string.IsNullOrEmpty(request.Reason))
                appointment.Reason = request.Reason;

            if (!string.IsNullOrEmpty(request.Notes))
                appointment.Notes = request.Notes;

            appointment.UpdatedAt = DateTime.UtcNow;
            appointment.UpdatedBy = Guid.Empty; // TODO: Get from current user context

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CancelAppointmentAsync(string appointmentId, string reason)
        {
            if (!Guid.TryParse(appointmentId, out var appointmentGuid))
                return false;

            var appointment = await _context.Appointments.FindAsync(Guid.Parse(appointmentId));
            if (appointment == null)
                return false;

            appointment.Status = "Cancelled";
            appointment.UpdatedAt = DateTime.UtcNow;
            appointment.UpdatedBy = Guid.Empty;

            // TODO: Add cancellation reason to notes
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RescheduleAppointmentAsync(string appointmentId, DateTime newAppointmentDate, string reason)
        {
            if (!Guid.TryParse(appointmentId, out var appointmentGuid))
                return false;

            var appointment = await _context.Appointments.FindAsync(Guid.Parse(appointmentId));
            if (appointment == null)
                return false;

            // Check for conflicts
            var appointmentEnd = newAppointmentDate.AddMinutes(30);
            var conflictingAppointment = await _context.Appointments
                .AnyAsync(a => a.DoctorId == appointment.DoctorId && 
                               a.Id != appointment.Id &&
                               a.AppointmentDate < appointmentEnd && 
                               a.AppointmentDate.AddMinutes(30) > newAppointmentDate &&
                               a.Status != "Cancelled");

            if (conflictingAppointment)
                throw new InvalidOperationException("Doctor has another appointment at this time");

            appointment.AppointmentDate = newAppointmentDate;
            appointment.UpdatedAt = DateTime.UtcNow;
            appointment.UpdatedBy = Guid.Empty;

            // Add reschedule reason to notes
            appointment.Notes = $"Rescheduled: {reason}";

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<AppointmentResponse> GetAppointmentByIdAsync(string appointmentId)
        {
            if (!Guid.TryParse(appointmentId, out var appointmentGuid))
                return null;

            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Department)
                .FirstOrDefaultAsync(a => a.Id == Guid.Parse(appointmentId));

            if (appointment == null)
                return null;

            return MapToAppointmentResponse(appointment);
        }

        public async Task<AppointmentListResponse> GetAppointmentListAsync(GetAppointmentListRequest request)
        {
            var query = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Department)
                .Where(a => a.Status != "Deleted");

            if (!string.IsNullOrEmpty(request.PatientId))
                query = query.Where(a => a.PatientId == Guid.Parse(request.PatientId));

            if (!string.IsNullOrEmpty(request.DoctorId))
                query = query.Where(a => a.DoctorId == Guid.Parse(request.DoctorId));

            if (!string.IsNullOrEmpty(request.DepartmentId))
                query = query.Where(a => a.DepartmentId == Guid.Parse(request.DepartmentId));

            if (request.AppointmentDateFrom.HasValue)
                query = query.Where(a => a.AppointmentDate >= request.AppointmentDateFrom.Value);

            if (request.AppointmentDateTo.HasValue)
                query = query.Where(a => a.AppointmentDate <= request.AppointmentDateTo.Value);

            if (!string.IsNullOrEmpty(request.Status))
                query = query.Where(a => a.Status == request.Status);

            if (!string.IsNullOrEmpty(request.Priority))
                query = query.Where(a => a.Priority == request.Priority);

            // Apply sorting
            query = request.SortOrder?.ToLower() == "asc"
                ? query.OrderBy(a => EF.Property<object>(a, request.SortBy))
                : query.OrderByDescending(a => EF.Property<object>(a, request.SortBy));

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var appointments = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(a => MapToAppointmentResponse(a))
                .ToListAsync();

            return new AppointmentListResponse
            {
                Appointments = appointments,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<AppointmentListResponse> GetAppointmentsByDoctorAsync(string doctorId, DateTime dateFrom, DateTime dateTo, string status)
        {
            if (!Guid.TryParse(doctorId, out var doctorGuid))
                return new AppointmentListResponse();

            var query = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Department)
                .Where(a => a.DoctorId == Guid.Parse(doctorId));

            if (dateFrom != default)
                query = query.Where(a => a.AppointmentDate >= dateFrom);

            if (dateTo != default)
                query = query.Where(a => a.AppointmentDate <= dateTo);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(a => a.Status == status);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / 20); // default page size

            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Department)
                .Where(a => a.DoctorId == Guid.Parse(doctorId))
                .OrderBy(a => a.AppointmentDate)
                .Select(a => MapToAppointmentResponse(a))
                .ToListAsync();

            return new AppointmentListResponse
            {
                Appointments = appointments,
                TotalCount = totalCount,
                PageNumber = 1,
                PageSize = 20,
                TotalPages = (int)Math.Ceiling((double)totalCount / 20)
            };
        }

        public async Task<AppointmentListResponse> GetAppointmentsByPatientAsync(string patientId, DateTime dateFrom, DateTime dateTo, string status)
        {
            if (!Guid.TryParse(patientId, out var patientGuid))
                return new AppointmentListResponse();

            var query = _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Department)
                .Where(a => a.PatientId == Guid.Parse(patientId));

            if (dateFrom != default)
                query = query.Where(a => a.AppointmentDate >= dateFrom);

            if (dateTo != default)
                query = query.Where(a => a.AppointmentDate <= dateTo);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(a => a.Status == status);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / 20);

            var appointments = await _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Department)
                .Where(a => a.PatientId == Guid.Parse(patientId))
                .OrderBy(a => a.AppointmentDate)
                .Select(a => MapToAppointmentResponse(a))
                .ToListAsync();

            return new AppointmentListResponse
            {
                Appointments = appointments,
                TotalCount = totalCount,
                PageNumber = 1,
                PageSize = 20,
                TotalPages = (int)Math.Ceiling((double)totalCount / 20)
            };
        }

        public async Task<AppointmentListResponse> GetAppointmentsByDepartmentAsync(string departmentId, DateTime dateFrom, DateTime dateTo, string status)
        {
            if (!Guid.TryParse(departmentId, out var deptGuid))
                return new AppointmentListResponse();

            var query = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => a.DepartmentId == Guid.Parse(departmentId));

            if (dateFrom != default)
                query = query.Where(a => a.AppointmentDate >= dateFrom);

            if (dateTo != default)
                query = query.Where(a => a.AppointmentDate <= dateTo);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(a => a.Status == status);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / 20);

            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => a.DepartmentId == Guid.Parse(departmentId))
                .OrderBy(a => a.AppointmentDate)
                .Select(a => MapToAppointmentResponse(a))
                .ToListAsync();

            return new AppointmentListResponse
            {
                Appointments = appointments,
                TotalCount = totalCount,
                PageNumber = 1,
                PageSize = 20,
                TotalPages = (int)Math.Ceiling((double)totalCount / 20)
            };
        }

        public async Task<bool> IsTimeSlotAvailableAsync(string doctorId, DateTime appointmentDate, TimeSpan duration)
        {
            if (!Guid.TryParse(doctorId, out var doctorGuid))
                return false;

            var appointmentEnd = appointmentDate.Add(duration);
            var conflictingAppointment = await _context.Appointments
                .AnyAsync(a => a.DoctorId == Guid.Parse(doctorId) && 
                               a.AppointmentDate < appointmentEnd && 
                               a.AppointmentDate.AddMinutes(30) > appointmentDate &&
                               a.Status != "Cancelled");

            return !conflictingAppointment;
        }

        public async Task<List<DateTime>> GetAvailableTimeSlotsAsync(string doctorId, DateTime date, TimeSpan slotDuration)
        {
            if (!Guid.TryParse(doctorId, out var doctorGuid))
                return new List<DateTime>();

            var startOfDay = new DateTime(slots[0].Year, slots[0].Month, slots[0].Day, 8, 0, 0); // 8 AM
            var endOfDay = new DateTime(slots[0].Year, slots[0].Month, slots[0].Day, 20, 0, 0); // 8 PM

            var existingAppointments = await _context.Appointments
                .Where(a => a.DoctorId == Guid.Parse(doctorId) && 
                           a.AppointmentDate.Date == date.Date &&
                           a.Status != "Cancelled")
                .Select(a => new { a.AppointmentDate, a.AppointmentDate.AddMinutes(30) })
                .ToListAsync();

            var availableSlots = new List<DateTime>();
            var currentSlot = startOfDay;

            while (currentSlot.Add(slotDuration) <= endOfDay)
            {
                var slotEnd = currentSlot.Add(slotDuration);
                var isOccupied = existingAppointments.Any(a => 
                    a.AppointmentDate < slotEnd && a.AppointmentDate.AddMinutes(30) > currentSlot);

                if (!isOccupied)
                {
                    availableSlots.Add(currentSlot);
                }

                currentSlot = currentSlot.Add(slotDuration);
            }

            return availableSlots;
        }

        private AppointmentResponse MapToAppointmentResponse(Appointment appointment)
        {
            return new AppointmentResponse
            {
                Id = appointment.Id.ToString(),
                PatientId = appointment.PatientId.ToString(),
                PatientName = appointment.Patient != null ? $"{appointment.Patient.FirstName} {appointment.Patient.LastName}" : string.Empty,
                PatientUHID = appointment.Patient?.UHID ?? string.Empty,
                DoctorId = appointment.DoctorId.ToString(),
                DoctorName = appointment.Doctor != null ? $"{appointment.Doctor.FirstName} {appointment.Doctor.LastName}" : string.Empty,
                DepartmentId = appointment.DepartmentId.ToString(),
                DepartmentName = appointment.Department?.Name ?? string.Empty,
                AppointmentDate = appointment.AppointmentDate,
                Status = appointment.Status,
                Priority = appointment.Priority,
                Reason = appointment.Reason,
                Notes = appointment.Notes,
                TokenId = appointment.Token?.Id.ToString() ?? string.Empty,
                TokenNumber = appointment.Token?.TokenNumber ?? 0,
                TokenDate = appointment.Token?.TokenDate ?? default,
                TokenStatus = appointment.Token?.Status ?? string.Empty,
                CreatedAt = appointment.CreatedAt,
                CreatedBy = appointment.CreatedBy.ToString()
            };
        }
    }
}
