using MediCore.Application.Common.Interfaces;
using MediCore.Application.Features.IPD.DTOs;
using MediCore.Application.Features.IPD.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Services
{
    public class AdmissionService : IAdmissionService
    {
        private readonly IApplicationDbContext _context;
        public AdmissionService(IApplicationDbContext context) { _context = context; }

        public async Task<AdmissionResponse> CreateAdmissionAsync(CreateAdmissionRequest request)
        {
            var admission = new Admission
            {
                PatientId = Guid.Parse(request.PatientId),
                WardId = Guid.Parse(request.WardId),
                DoctorId = Guid.Parse(request.DoctorId),
                AdmissionDate = request.AdmissionDate,
                Status = "Admitted",
                AdmissionType = request.AdmissionType,
                CreatedAt = DateTime.UtcNow
            };
            _context.Admissions.Add(admission);
            await _context.SaveChangesAsync();
            return await GetAdmissionByIdAsync(admission.Id.ToString()) ?? throw new InvalidOperationException("Failed to create admission");
        }

        public async Task<AdmissionResponse?> GetAdmissionByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var adm = await _context.Admissions.Include(a => a.Patient).Include(a => a.Ward).Include(a => a.Doctor).FirstOrDefaultAsync(a => a.Id == guid);
            if (adm == null) return null;
            return MapToResponse(adm);
        }

        public async Task<AdmissionResponse?> UpdateAdmissionAsync(string id, UpdateAdmissionRequest request)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var adm = await _context.Admissions.FirstOrDefaultAsync(a => a.Id == guid);
            if (adm == null) return null;
            if (request.DischargeDate.HasValue) adm.DischargeDate = request.DischargeDate;
            if (!string.IsNullOrWhiteSpace(request.Status)) adm.Status = request.Status;
            await _context.SaveChangesAsync();
            return await GetAdmissionByIdAsync(id);
        }

        public async Task<bool> DeleteAdmissionAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return false;
            var adm = await _context.Admissions.FirstOrDefaultAsync(a => a.Id == guid);
            if (adm == null) return false;
            _context.Admissions.Remove(adm);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<AdmissionListResponse> GetAdmissionsAsync(string? status = null, int pageNumber = 1, int pageSize = 20)
        {
            var query = _context.Admissions.Include(a => a.Patient).Include(a => a.Ward).Include(a => a.Doctor).AsQueryable();
            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(a => a.Status == status);
            var total = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return new AdmissionListResponse
            {
                Admissions = items.Select(MapToResponse).ToList(),
                TotalCount = total
            };
        }

        private static AdmissionResponse MapToResponse(Admission a)
        {
            return new AdmissionResponse
            {
                Id = a.Id.ToString(),
                PatientId = a.PatientId.ToString(),
                PatientName = a.Patient != null ? $"{a.Patient.FirstName} {a.Patient.LastName}" : string.Empty,
                WardId = a.WardId.ToString(),
                WardName = a.Ward != null ? a.Ward.Name : string.Empty,
                DoctorId = a.DoctorId.ToString(),
                DoctorName = a.Doctor != null ? $"{a.Doctor.FirstName} {a.Doctor.LastName}" : string.Empty,
                AdmissionDate = a.AdmissionDate,
                DischargeDate = a.DischargeDate,
                AdmissionType = a.AdmissionType,
                Status = a.Status,
                CreatedAt = a.CreatedAt
            };
        }
    }
}
