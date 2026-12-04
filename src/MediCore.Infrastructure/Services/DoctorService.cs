using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IApplicationDbContext _context;

        public DoctorService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateDoctorAsync(CreateDoctorRequest request)
        {
            var doctor = new Doctor
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Specialization = request.Specialization,
                Qualification = request.Qualification,
                Gender = request.Gender,
                ContactNumber = request.ContactNumber,
                Email = request.Email,
                HospitalId = request.HospitalId,
                DepartmentId = request.DepartmentId,
                LicenseNumber = request.LicenseNumber,
                ExperienceYears = request.ExperienceYears,
                ConsultationFee = request.ConsultationFee,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = Guid.Empty
            };

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            return doctor.Id.ToString();
        }

        public async Task<bool> UpdateDoctorAsync(UpdateDoctorRequest request)
        {
            if (!Guid.TryParse(request.DoctorId, out var doctorGuid))
                return false;

            var doctor = await _context.Doctors.FindAsync(Guid.Parse(request.DoctorId));
            if (doctor == null)
                return false;

            if (!string.IsNullOrEmpty(request.FirstName))
                doctor.FirstName = request.FirstName;
            if (!string.IsNullOrEmpty(request.LastName))
                doctor.LastName = request.LastName;
            if (!string.IsNullOrEmpty(request.Specialization))
                doctor.Specialization = request.Specialization;
            if (!string.IsNullOrEmpty(request.Qualification))
                doctor.Qualification = request.Qualification;
            if (!string.IsNullOrEmpty(request.Gender))
                doctor.Gender = request.Gender;
            if (!string.IsNullOrEmpty(request.ContactNumber))
                doctor.ContactNumber = request.ContactNumber;
            if (!string.IsNullOrEmpty(request.Email))
                doctor.Email = request.Email;
            if (!string.IsNullOrEmpty(request.Specialization))
                doctor.Specialization = request.Specialization;
            if (!string.IsNullOrEmpty(request.Qualification))
                doctor.Qualification = request.Qualification;
            if (!string.IsNullOrEmpty(request.LicenseNumber))
                doctor.LicenseNumber = request.LicenseNumber;
            if (request.ExperienceYears.HasValue)
                doctor.ExperienceYears = request.ExperienceYears.Value;
            if (request.ConsultationFee.HasValue)
                doctor.ConsultationFee = request.ConsultationFee.Value;
            if (request.IsActive.HasValue)
                doctor.IsActive = request.IsActive.Value;

            doctor.UpdatedAt = DateTime.UtcNow;
            doctor.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteDoctorAsync(string doctorId)
        {
            if (!Guid.TryParse(doctorId, out var doctorGuid))
                return false;

            var doctor = await _context.Doctors.FindAsync(Guid.Parse(doctorId));
            if (doctor == null)
                return false;

            doctor.IsActive = false;
            doctor.UpdatedAt = DateTime.UtcNow;
            doctor.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<DoctorResponse> GetDoctorByIdAsync(string doctorId)
        {
            if (!Guid.TryParse(doctorId, out var doctorGuid))
                return null;

            var doctor = await _context.Doctors
                .Include(d => d.Hospital)
                .Include(d => d.Department)
                .FirstOrDefaultAsync(d => d.Id == Guid.Parse(doctorId));

            if (doctor == null)
                return null;

            return MapToDoctorResponse(doctor);
        }

        public async Task<DoctorListResponse> GetDoctorListAsync(DoctorSearchRequest request)
        {
            var query = _context.Doctors
                .Include(d => d.Hospital)
                .Include(d => d.Department)
                .Where(d => d.IsActive);

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(d => d.FirstName.Contains(request.SearchTerm) || 
                                        d.LastName.Contains(request.SearchTerm) ||
                                        d.Specialization.Contains(request.SearchTerm));

            if (!string.IsNullOrEmpty(request.Specialization))
                query = query.Where(d => d.Specialization == request.Specialization);

            if (!string.IsNullOrEmpty(request.DepartmentId))
                query = query.Where(d => d.DepartmentId == Guid.Parse(request.DepartmentId));

            if (!string.IsNullOrEmpty(request.HospitalId))
                query = query.Where(d => d.HospitalId == Guid.Parse(request.HospitalId));

            if (!string.IsNullOrEmpty(request.Status))
                query = query.Where(d => d.Status == request.Status);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var doctors = await query
                .Include(d => d.Hospital)
                .Include(d => d.Department)
                .OrderBy(d => d.LastName)
                .ThenBy(d => d.FirstName)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(d => MapToDoctorResponse(d))
                .ToListAsync();

            return new DoctorListResponse
            {
                Doctors = doctors,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<DoctorScheduleResponse> GetDoctorScheduleAsync(string doctorId, DateTime date)
        {
            if (!Guid.TryParse(doctorId, out var doctorGuid))
                return null;

            var schedules = await _context.DoctorSchedules
                .Where(ds => ds.DoctorId == Guid.Parse(doctorId) && ds.Date.Date == date.Date)
                .ToListAsync();

            var slots = new List<TimeSlotResponse>();
            foreach (var schedule in schedules)
            {
                var duration = (int)(schedule.EndTime - schedule.StartTime).TotalMinutes;
                var slotCount = duration / 15; // 15-minute slots

                for (int i = 0; i < slotCount; i++)
                {
                    var slotStart = schedule.StartTime.Add(TimeSpan.FromMinutes(i * 15));
                    var slotEnd = slotStart.Add(TimeSpan.FromMinutes(15));

                    // Check if slot is booked
                    var isBooked = await _context.Appointments
                        .AnyAsync(a => a.DoctorId == Guid.Parse(doctorId) &&
                                      a.AppointmentDate.TimeOfDay == slotStart &&
                                      a.Status != "Cancelled");

                    slots.Add(new TimeSlotResponse
                    {
                        StartTime = slotStart,
                        EndTime = slotEnd,
                        Status = isBooked ? "Booked" : "Available",
                        AppointmentId = null
                    });
                }
            }

            return new DoctorScheduleResponse
            {
                DoctorId = doctorId,
                DoctorName = string.Empty, // Would need to fetch doctor info
                Date = date,
                Slots = slots
            };
        }

        public async Task<DoctorAvailabilityResponse> GetDoctorAvailabilityAsync(string doctorId, DateTime dateFrom, DateTime dateTo)
        {
            if (!Guid.TryParse(doctorId, out var doctorGuid))
                return null;

            var schedules = await _context.DoctorSchedules
                .Where(ds => ds.DoctorId == Guid.Parse(doctorId) && ds.Date >= dateFrom && ds.Date <= dateTo)
                .ToListAsync();

            var availability = new DoctorAvailabilityResponse
            {
                DoctorId = doctorId,
                DoctorName = string.Empty, // Would need to fetch doctor info
                DateFrom = dateFrom,
                DateTo = dateTo,
                Schedules = schedules
            };

            return availability;
        }

        private DoctorResponse MapToDoctorResponse(Doctor doctor)
        {
            return new DoctorResponse
            {
                Id = doctor.Id.ToString(),
                FirstName = doctor.FirstName,
                LastName = doctor.LastName,
                FullName = $"{doctor.FirstName} {doctor.LastName}",
                Specialization = doctor.Specialization,
                Qualification = doctor.Qualification,
                Gender = doctor.Gender,
                ContactNumber = doctor.ContactNumber,
                Email = doctor.Email,
                HospitalId = doctor.HospitalId.ToString(),
                HospitalName = doctor.Hospital?.Name ?? string.Empty,
                DepartmentId = doctor.DepartmentId?.ToString() ?? string.Empty,
                DepartmentName = doctor.Department?.Name ?? string.Empty,
                LicenseNumber = doctor.LicenseNumber,
                ExperienceYears = doctor.ExperienceYears,
                ConsultationFee = doctor.ConsultationFee,
                IsActive = doctor.IsActive
            };
        }
    }
}
