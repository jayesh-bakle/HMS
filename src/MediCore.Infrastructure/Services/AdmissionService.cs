using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Services
{
    public class AdmissionService : IAdmissionService
    {
        private readonly IApplicationDbContext _context;

        public AdmissionService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateAdmissionAsync(CreateAdmissionRequest request)
        {
            if (!Guid.TryParse(request.PatientId, out var patientGuid))
                throw new ArgumentException("Invalid patient ID");

            if (!Guid.TryParse(request.WardId, out var wardGuid))
                throw new ArgumentException("Invalid ward ID");

            if (!Guid.TryParse(request.DoctorId, out var doctorGuid))
                throw new ArgumentException("Invalid doctor ID");

            var patient = await _context.Patients.FindAsync(Guid.Parse(request.PatientId));
            if (patient == null)
                throw new ArgumentException("Patient not found");

            var ward = await _context.Wards.FindAsync(Guid.Parse(request.WardId));
            if (ward == null)
                throw new ArgumentException("Ward not found");

            var doctor = await _context.Doctors.FindAsync(Guid.Parse(request.DoctorId));
            if (doctor == null)
                throw new ArgumentException("Doctor not found");

            // Check bed availability
            var bed = await _context.Beds
                .FirstOrDefaultAsync(b => b.WardId == Guid.Parse(request.WardId) && b.BedStatus == "Available");

            if (bed == null)
                throw new InvalidOperationException("No available beds in the selected ward");

            var admission = new Admission
            {
                Id = Guid.NewGuid(),
                PatientId = Guid.Parse(request.PatientId),
                WardId = Guid.Parse(request.WardId),
                DoctorId = Guid.Parse(request.DoctorId),
                AdmissionDate = request.AdmissionDate,
                AdmissionType = request.AdmissionType,
                Status = request.Status,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = Guid.Empty
            };

            // Assign bed
            if (request.BedId != null && Guid.TryParse(request.BedId, out var bedGuid))
            {
                var bed = await _context.Beds.FindAsync(Guid.Parse(request.BedId));
                if (bed != null && bed.BedStatus == "Available")
                {
                    bed.BedStatus = "Occupied";
                    bed.AdmissionId = admission.Id;
                }

            _context.Admissions.Add(admission);
            await _context.SaveChangesAsync();

            return admission.Id.ToString();
        }

        public async Task<bool> UpdateAdmissionAsync(UpdateAdmissionRequest request)
        {
            if (!Guid.TryParse(request.AdmissionId, out var admissionGuid))
                return false;

            var admission = await _context.Admissions.FindAsync(Guid.Parse(request.AdmissionId));
            if (admission == null)
                return false;

            if (!string.IsNullOrEmpty(request.WardId) && Guid.TryParse(request.WardId, out var wardGuid))
                admission.WardId = wardGuid;

            if (!string.IsNullOrEmpty(request.DoctorId) && Guid.TryParse(request.DoctorId, out var doctorGuid))
                admission.DoctorId = doctorGuid;

            if (request.DischargeDate.HasValue)
                admission.DischargeDate = request.DischargeDate.Value;

            if (!string.IsNullOrEmpty(request.Status))
                admission.Status = request.Status;

            if (!string.IsNullOrEmpty(request.Notes))
                admission.Notes = request.Notes;

            admission.UpdatedAt = DateTime.UtcNow;
            admission.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DischargePatientAsync(string admissionId, DateTime dischargeDate, string dischargeType, string dischargeSummary, string dischargeInstructions, string dischargeCondition)
        {
            if (!Guid.TryParse(admissionId, out var admissionGuid))
                return false;

            var admission = await _context.Admissions.FindAsync(Guid.Parse(admissionId));
            if (admission == null)
                return false;

            admission.DischargeDate = dischargeDate;
            admission.DischargeType = dischargeType;
            admission.DischargeSummary = dischargeSummary;
            admission.DischargeInstructions = dischargeInstructions;
            admission.DischargeCondition = dischargeCondition;
            admission.Status = "Discharged";
            admission.DischargeDate = dischargeDate;
            admission.UpdatedAt = DateTime.UtcNow;
            admission.UpdatedBy = Guid.Empty;

            // Release bed if assigned
            if (admission.BedId.HasValue)
            {
                var bed = await _context.Beds.FindAsync(admission.BedId);
                if (bed != null)
                {
                    bed.BedStatus = "Available";
                    bed.AdmissionId = null;
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> TransferPatientAsync(string admissionId, string fromWardId, string toWardId, string reason)
        {
            if (!Guid.TryParse(admissionId, out var admissionGuid))
                return false;

            if (!Guid.TryParse(fromWardId, out var fromWardGuid) || !Guid.TryParse(toWardId, out var toWardGuid))
                return false;

            var admission = await _context.Admissions.FindAsync(Guid.Parse(admissionId));
            if (admission == null)
                return false;

            // Release current bed
            if (admission.BedId.HasValue)
            {
                var oldBed = await _context.Beds.FindAsync(admission.BedId);
                if (oldBed != null)
                {
                    oldBed.BedStatus = "Available";
                    oldBed.AdmissionId = null;
                }
            }

            // Check if target ward has available bed
            var availableBed = await _context.Beds
                .FirstOrDefaultAsync(b => b.WardId == Guid.Parse(toWardId) && b.BedStatus == "Available");

            if (admission.BedId.HasValue)
            {
                var oldBed = await _context.Beds.FindAsync(admission.BedId);
                if (oldBed != null)
                {
                    oldBed.BedStatus = "Available";
                    oldBed.AdmissionId = null;
                }
            }

            // Assign new bed if available
            var newBed = await _context.Beds
                .FirstOrDefaultAsync(b => b.WardId == Guid.Parse(toWardId) && b.BedStatus == "Available");

            if (newBed != null)
            {
                newBed.BedStatus = "Occupied";
                newBed.AdmissionId = admission.Id;
                admission.BedId = newBed.Id;
            }

            admission.WardId = Guid.Parse(toWardId);
            admission.UpdatedAt = DateTime.UtcNow;
            admission.UpdatedBy = Guid.Empty;

            // Add transfer note
            admission.Notes = $"Transferred: {reason}";

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<AdmissionResponse> GetAdmissionByIdAsync(string admissionId)
        {
            if (!Guid.TryParse(admissionId, out var admissionGuid))
                return null;

            var admission = await _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Ward)
                .Include(a => a.Doctor)
                .Include(a => a.Bed)
                .FirstOrDefaultAsync(a => a.Id == Guid.Parse(admissionId));

            if (admission == null)
                return null;

            return MapToAdmissionResponse(admission);
        }

        public async Task<AdmissionListResponse> GetAdmissionListAsync(AdmissionSearchRequest request)
        {
            var query = _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Ward)
                .Include(a => a.Doctor)
                .Where(a => a.Status != "Deleted");

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(a => a.Patient.FirstName.Contains(request.SearchTerm) || 
                                        a.Patient.LastName.Contains(request.SearchTerm) ||
                                        a.Patient.UHID.Contains(request.SearchTerm));

            if (!string.IsNullOrEmpty(request.PatientId))
                query = query.Where(a => a.PatientId == Guid.Parse(request.PatientId));

            if (!string.IsNullOrEmpty(request.WardId))
                query = query.Where(a => a.WardId == Guid.Parse(request.WardId));

            if (!string.IsNullOrEmpty(request.DoctorId))
                query = query.Where(a => a.DoctorId == Guid.Parse(request.DoctorId));

            if (request.AdmissionDateFrom.HasValue)
                query = query.Where(a => a.AdmissionDate >= request.AdmissionDateFrom.Value);

            if (request.AdmissionDateTo.HasValue)
                query = query.Where(a => a.AdmissionDate <= request.AdmissionDateTo.Value);

            if (!string.IsNullOrEmpty(request.Status))
                query = query.Where(a => a.Status == request.Status);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var admissions = await query
                .Include(a => a.Patient)
                .Include(a => a.Ward)
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.AdmissionDate)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(a => MapToAdmissionResponse(a))
                .ToListAsync();

            return new AdmissionListResponse
            {
                Admissions = admissions,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<AdmissionListResponse> GetAdmissionsByPatientAsync(string patientId, DateTime? admissionDateFrom, DateTime? admissionDateTo, string status)
        {
            if (!Guid.TryParse(patientId, out var patientGuid))
                return new AdmissionListResponse();

            var query = _context.Admissions
                .Include(a => a.Ward)
                .Include(a => a.Doctor)
                .Where(a => a.PatientId == Guid.Parse(patientId));

            if (admissionDateFrom.HasValue)
                query = query.Where(a => a.AdmissionDate >= admissionDateFrom.Value);

            if (admissionDateTo.HasValue)
                query = query.Where(a => a.AdmissionDate <= admissionDateTo.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(a => a.Status == status);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / 20);

            var admissions = await query
                .Include(a => a.Ward)
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.AdmissionDate)
                .Select(a => MapToAdmissionResponse(a))
                .ToListAsync();

            return new AdmissionListResponse
            {
                Admissions = admissions,
                TotalCount = totalCount,
                PageNumber = 1,
                PageSize = 20,
                TotalPages = totalPages
            };
        }

        public async Task<AdmissionListResponse> GetAdmissionsByWardAsync(string wardId, DateTime? admissionDateFrom, DateTime? admissionDateTo, string status)
        {
            if (!Guid.TryParse(wardId, out var wardGuid))
                return new AdmissionListResponse();

            var query = _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => a.WardId == Guid.Parse(wardId));

            if (admissionDateFrom.HasValue)
                query = query.Where(a => a.AdmissionDate >= admissionDateFrom.Value);

            if (admissionDateTo.HasValue)
                query = query.Where(a => a.AdmissionDate <= admissionDateTo.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(a => a.Status == status);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / 20);

            var admissions = await query
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.AdmissionDate)
                .Select(a => MapToAdmissionResponse(a))
                .ToListAsync();

            return new AdmissionListResponse
            {
                Admissions = admissions,
                TotalCount = totalCount,
                PageNumber = 1,
                PageSize = 20,
                TotalPages = totalPages
            };
        }

        public async Task<AdmissionListResponse> GetAdmissionsByDoctorAsync(string doctorId, DateTime? admissionDateFrom, DateTime? admissionDateTo, string status)
        {
            if (!Guid.TryParse(doctorId, out var doctorGuid))
                return new AdmissionListResponse();

            var query = _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Ward)
                .Where(a => a.DoctorId == Guid.Parse(doctorId));

            if (admissionDateFrom.HasValue)
                query = query.Where(a => a.AdmissionDate >= admissionDateFrom.Value);

            if (admissionDateTo.HasValue)
                query = query.Where(a => a.AdmissionDate <= admissionDateTo.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(a => a.Status == status);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / 20);

            var admissions = await query
                .Include(a => a.Patient)
                .Include(a => a.Ward)
                .OrderByDescending(a => a.AdmissionDate)
                .Select(a => MapToAdmissionResponse(a))
                .ToListAsync();

            return new AdmissionListResponse
            {
                Admissions = admissions,
                TotalCount = totalCount,
                PageNumber = 1,
                PageSize = 20,
                TotalPages = totalPages
            };
        }

        public async Task<DischargeSummaryResponse> GetDischargeSummaryAsync(string admissionId)
        {
            if (!Guid.TryParse(admissionId, out var admissionGuid))
                return null;

            var admission = await _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Ward)
                .Include(a => a.Bed)
                .Include(a => a.AdmissionItems)
                .FirstOrDefaultAsync(a => a.Id == Guid.Parse(admissionId));

            if (admission == null)
                return null;

            var items = new List<DischargeItemResponse>();
            if (admission.AdmissionItems != null)
            {
                foreach (var item in admission.AdmissionItems)
                {
                    items.Add(new DischargeItemResponse
                    {
                        ItemType = item.ItemType,
                        Description = item.Description,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        DiscountAmount = item.DiscountAmount,
                        TaxAmount = item.TaxAmount,
                        TotalAmount = item.TotalAmount
                    });
                }
            }

            return new DischargeSummaryResponse
            {
                AdmissionId = admission.Id.ToString(),
                PatientName = $"{admission.Patient.FirstName} {admission.Patient.LastName}",
                PatientUHID = admission.Patient.UHID,
                AdmissionDate = admission.AdmissionDate,
                DischargeDate = admission.DischargeDate,
                AdmissionType = admission.AdmissionType,
                DischargeType = admission.DischargeType,
                DischargeSummary = admission.DischargeSummary,
                DischargeInstructions = admission.DischargeInstructions,
                DischargeCondition = admission.DischargeCondition,
                AttendingDoctor = $"{admission.Doctor.FirstName} {admission.Doctor.LastName}",
                Items = items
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

        private AdmissionResponse MapToAdmissionResponse(Admission admission)
        {
            return new AdmissionResponse
            {
                Id = admission.Id.ToString(),
                PatientId = admission.PatientId.ToString(),
                PatientName = $"{admission.Patient.FirstName} {admission.Patient.LastName}",
                PatientUHID = admission.Patient.UHID,
                WardId = admission.WardId.ToString(),
                WardName = admission.Ward?.Name ?? string.Empty,
                BedId = admission.BedId?.ToString(),
                BedNumber = admission.Bed?.BedNumber ?? string.Empty,
                DoctorId = admission.DoctorId.ToString(),
                DoctorName = $"{admission.Doctor.FirstName} {admission.Doctor.LastName}",
                AdmissionDate = admission.AdmissionDate,
                DischargeDate = admission.DischargeDate,
                AdmissionType = admission.AdmissionType,
                Status = admission.Status,
                Notes = admission.Notes,
                CreatedAt = admission.CreatedAt,
                CreatedBy = admission.CreatedBy.ToString()
            };
        }
    }
}
