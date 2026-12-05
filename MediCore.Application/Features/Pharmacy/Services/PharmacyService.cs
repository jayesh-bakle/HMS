using MediCore.Application.Common.Interfaces;
using MediCore.Application.Features.Pharmacy.DTOs;
using MediCore.Application.Features.Pharmacy.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Pharmacy.Services
{
    public class PrescriptionService : IPrescriptionService
    {
        private readonly IApplicationDbContext _context;
        public PrescriptionService(IApplicationDbContext context) { _context = context; }

        public async Task<PrescriptionResponse> CreatePrescriptionAsync(CreatePrescriptionRequest request)
        {
            var prescription = new Prescription
            {
                PatientId = Guid.Parse(request.PatientId),
                DoctorId = Guid.Parse(request.DoctorId),
                AppointmentId = string.IsNullOrWhiteSpace(request.AppointmentId) ? null : Guid.Parse(request.AppointmentId),
                PrescriptionDate = request.PrescriptionDate,
                Status = request.Status,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow
            };
            _context.Prescriptions.Add(prescription);
            await _context.SaveChangesAsync();
            return MapToResponse(prescription);
        }

        public async Task<PrescriptionResponse?> GetPrescriptionByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var p = await _context.Prescriptions.Include(p => p.Patient).Include(p => p.Doctor).FirstOrDefaultAsync(p => p.Id == guid);
            if (p == null) return null;
            return MapToResponse(p);
        }

        public async Task<PrescriptionResponse?> UpdatePrescriptionAsync(string id, UpdatePrescriptionRequest request)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var p = await _context.Prescriptions.FirstOrDefaultAsync(p => p.Id == guid);
            if (p == null) return null;
            p.Notes = request.Notes;
            p.Status = request.Status;
            p.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return await GetPrescriptionByIdAsync(id);
        }

        public async Task<bool> DeletePrescriptionAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return false;
            var p = await _context.Prescriptions.FirstOrDefaultAsync(p => p.Id == guid);
            if (p == null) return false;
            _context.Prescriptions.Remove(p);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PrescriptionListResponse> GetPrescriptionsAsync(string? status = null, int pageNumber = 1, int pageSize = 20)
        {
            var query = _context.Prescriptions.Include(p => p.Patient).Include(p => p.Doctor).AsQueryable();
            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(p => p.Status == status);
            var total = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PrescriptionListResponse
            {
                Prescriptions = items.Select(MapToResponse).ToList(),
                TotalCount = total
            };
        }

        private static PrescriptionResponse MapToResponse(Prescription p)
        {
            return new PrescriptionResponse
            {
                Id = p.Id.ToString(),
                PatientId = p.PatientId.ToString(),
                PatientName = p.Patient != null ? $"{p.Patient.FirstName} {p.Patient.LastName}" : string.Empty,
                DoctorId = p.DoctorId.ToString(),
                DoctorName = p.Doctor != null ? $"{p.Doctor.FirstName} {p.Doctor.LastName}" : string.Empty,
                AppointmentId = p.AppointmentId?.ToString(),
                PrescriptionDate = p.PrescriptionDate,
                Notes = p.Notes,
                Status = p.Status,
                Items = new(),
                CreatedAt = p.CreatedAt
            };
        }
    }

    public class MedicineService : IMedicineService
    {
        private readonly IApplicationDbContext _context;
        public MedicineService(IApplicationDbContext context) { _context = context; }

        public async Task<MedicineResponse> CreateMedicineAsync(CreateMedicineRequest request)
        {
            var medicine = new Medicine
            {
                Name = request.Name,
                GenericName = request.GenericName,
                BrandName = request.BrandName,
                Category = request.Category,
                Manufacturer = request.Manufacturer,
                Unit = request.Unit,
                Strength = request.Strength,
                HSNCode = request.HSNCode,
                GSTRate = request.GSTRate,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow
            };
            _context.Medicines.Add(medicine);
            await _context.SaveChangesAsync();
            return MapToResponse(medicine);
        }

        public async Task<MedicineResponse?> GetMedicineByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var m = await _context.Medicines.FirstOrDefaultAsync(m => m.Id == guid);
            if (m == null) return null;
            return MapToResponse(m);
        }

        public async Task<MedicineResponse?> UpdateMedicineAsync(string id, CreateMedicineRequest request)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var m = await _context.Medicines.FirstOrDefaultAsync(m => m.Id == guid);
            if (m == null) return null;
            m.Name = request.Name;
            m.GenericName = request.GenericName;
            m.BrandName = request.BrandName;
            m.Category = request.Category;
            m.Manufacturer = request.Manufacturer;
            m.Unit = request.Unit;
            m.Strength = request.Strength;
            m.HSNCode = request.HSNCode;
            m.GSTRate = request.GSTRate;
            m.IsActive = request.IsActive;
            m.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return MapToResponse(m);
        }

        public async Task<bool> DeleteMedicineAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return false;
            var m = await _context.Medicines.FirstOrDefaultAsync(m => m.Id == guid);
            if (m == null) return false;
            _context.Medicines.Remove(m);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<MedicineListResponse> GetMedicinesAsync(string? category = null, int pageNumber = 1, int pageSize = 20)
        {
            var query = _context.Medicines.AsQueryable();
            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(m => m.Category == category);
            var total = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return new MedicineListResponse
            {
                Medicines = items.Select(MapToResponse).ToList(),
                TotalCount = total
            };
        }

        private static MedicineResponse MapToResponse(Medicine m)
        {
            return new MedicineResponse
            {
                Id = m.Id.ToString(),
                Name = m.Name,
                GenericName = m.GenericName,
                BrandName = m.BrandName,
                Category = m.Category,
                Manufacturer = m.Manufacturer,
                Unit = m.Unit,
                Strength = m.Strength,
                HSNCode = m.HSNCode,
                GSTRate = m.GSTRate,
                IsActive = m.IsActive,
                CreatedAt = m.CreatedAt
            };
        }
    }
}
