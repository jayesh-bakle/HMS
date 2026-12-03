using MediCore.Application.Features.PatientRegistration.DTOs;
using MediCore.Application.Features.PatientRegistration.Interfaces;
using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System;

namespace MediCore.Application.Features.PatientRegistration.Services
{
    public class PatientService : IPatientService
    {
        private readonly IApplicationDbContext _context;

        public PatientService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreatePatientAsync(CreatePatientRequest request)
        {
            // Validate uniqueness
            if (!await IsPhoneNumberUniqueAsync(request.PhoneNumber))
                throw new InvalidOperationException("Phone number already registered");

            if (!string.IsNullOrEmpty(request.Email) && !await IsEmailUniqueAsync(request.Email))
                throw new InvalidOperationException("Email already registered");

            if (!string.IsNullOrEmpty(request.AbhaId) && !await IsAbhaIdUniqueAsync(request.AbhaId))
                throw new InvalidOperationException("ABHA ID already registered");

            // Generate UHID
            var uhid = await GenerateUHIDAsync("HOSP001"); // Default hospital for now

            var patient = new Patient
            {
                Id = Guid.NewGuid(),
                UHID = uhid,
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                BloodGroup = request.BloodGroup,
                MaritalStatus = request.MaritalStatus,
                Nationality = request.Nationality,
                Address = request.Address,
                PhoneNumber = request.PhoneNumber,
                Email = request.Email,
                EmergencyContactName = request.EmergencyContactName,
                EmergencyContactPhone = request.EmergencyContactPhone,
                EmergencyContactRelation = request.EmergencyContactRelation,
                Allergies = request.Allergies,
                MedicalHistory = request.MedicalHistory,
                ExistingDiseases = request.ExistingDiseases,
                PreviousSurgeries = request.PreviousSurgeries,
                AbhaId = request.AbhaId,
                ProfilePictureUrl = request.ProfilePictureUrl,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty, // TODO: Get from current user context
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = Guid.Empty,
                Status = "Active"
            };

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            return patient.UHID;
        }

        public async Task<bool> UpdatePatientAsync(UpdatePatientRequest request)
        {
            if (!Guid.TryParse(request.PatientId, out var patientId))
                return false;

            var patient = await _context.Patients.FindAsync(patientId);
            if (patient == null)
                return false;

            // Update fields if provided
            if (!string.IsNullOrEmpty(request.FirstName))
                patient.FirstName = request.FirstName;
            if (!string.IsNullOrEmpty(request.MiddleName))
                patient.MiddleName = request.MiddleName;
            if (!string.IsNullOrEmpty(request.LastName))
                patient.LastName = request.LastName;
            if (request.DateOfBirth != default)
                patient.DateOfBirth = request.DateOfBirth;
            if (!string.IsNullOrEmpty(request.Gender))
                patient.Gender = request.Gender;
            if (!string.IsNullOrEmpty(request.BloodGroup))
                patient.BloodGroup = request.BloodGroup;
            if (!string.IsNullOrEmpty(request.MaritalStatus))
                patient.MaritalStatus = request.MaritalStatus;
            if (!string.IsNullOrEmpty(request.Nationality))
                patient.Nationality = request.Nationality;
            if (!string.IsNullOrEmpty(request.Address))
                patient.Address = request.Address;
            if (!string.IsNullOrEmpty(request.PhoneNumber))
                patient.PhoneNumber = request.PhoneNumber;
            if (!string.IsNullOrEmpty(request.Email))
                patient.Email = request.Email;
            if (!string.IsNullOrEmpty(request.EmergencyContactName))
                patient.EmergencyContactName = request.EmergencyContactName;
            if (!string.IsNullOrEmpty(request.EmergencyContactPhone))
                patient.EmergencyContactPhone = request.EmergencyContactPhone;
            if (!string.IsNullOrEmpty(request.EmergencyContactRelation))
                patient.EmergencyContactRelation = request.EmergencyContactRelation;
            if (!string.IsNullOrEmpty(request.Allergies))
                patient.Allergies = request.Allergies;
            if (!string.IsNullOrEmpty(request.MedicalHistory))
                patient.MedicalHistory = request.MedicalHistory;
            if (!string.IsNullOrEmpty(request.ExistingDiseases))
                patient.ExistingDiseases = request.ExistingDiseases;
            if (!string.IsNullOrEmpty(request.PreviousSurgeries))
                patient.PreviousSurgeries = request.PreviousSurgeries;
            if (!string.IsNullOrEmpty(request.AbhaId))
                patient.AbhaId = request.AbhaId;
            if (!string.IsNullOrEmpty(request.ProfilePictureUrl))
                patient.ProfilePictureUrl = request.ProfilePictureUrl;

            patient.UpdatedAt = DateTime.UtcNow;
            patient.UpdatedBy = Guid.Empty; // TODO: Get from current user context

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePatientAsync(string patientId)
        {
            if (!Guid.TryParse(patientId, out var patientGuid))
                return false;

            var patient = await _context.Patients.FindAsync(patientGuid);
            if (patient == null)
                return false;

            // Soft delete
            patient.Status = "Deleted";
            patient.UpdatedAt = DateTime.UtcNow;
            patient.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string> GenerateUHIDAsync(string hospitalId)
        {
            var today = DateTime.Today;
            var prefix = "UHID";
            var datePart = today.ToString("yyyyMMdd");
            
            // Get the last UHID for today
            var lastUhid = await _context.Patients
                .Where(p => p.UHID.StartsWith($"{prefix}{datePart}"))
                .OrderByDescending(p => p.UHID)
                .Select(p => p.UHID)
                .FirstOrDefaultAsync();

            int sequence = 1;
            if (!string.IsNullOrEmpty(lastUhid))
            {
                var lastSequence = lastUhid.Substring(lastUhid.Length - 4);
                if (int.TryParse(lastSequence, out int lastSeq))
                {
                    sequence = lastSeq + 1;
                }
            }

            return $"{prefix}{datePart}{sequence:D4}";
        }

        public async Task<bool> MergePatientRecordsAsync(string sourcePatientId, string targetPatientId)
        {
            if (!Guid.TryParse(sourcePatientId, out var sourceGuid) || 
                !Guid.TryParse(targetPatientId, out var targetGuid))
                return false;

            if (sourcePatientId == targetPatientId)
                return false;

            var sourcePatient = await _context.Patients.FindAsync(Guid.Parse(sourcePatientId));
            var targetPatient = await _context.Patients.FindAsync(Guid.Parse(targetPatientId));

            if (sourcePatient == null || targetPatient == null)
                return false;

            // Merge data from source to target
            if (string.IsNullOrEmpty(targetPatient.MiddleName) && !string.IsNullOrEmpty(sourcePatient.MiddleName))
                targetPatient.MiddleName = sourcePatient.MiddleName;

            if (string.IsNullOrEmpty(targetPatient.Email) && !string.IsNullOrEmpty(sourcePatient.Email))
                targetPatient.Email = sourcePatient.Email;

            if (string.IsNullOrEmpty(targetPatient.EmergencyContactName) && !string.IsNullOrEmpty(sourcePatient.EmergencyContactName))
                targetPatient.EmergencyContactName = sourcePatient.EmergencyContactName;

            if (string.IsNullOrEmpty(targetPatient.EmergencyContactPhone) && !string.IsNullOrEmpty(sourcePatient.EmergencyContactPhone))
                targetPatient.EmergencyContactPhone = sourcePatient.EmergencyContactPhone;

            if (string.IsNullOrEmpty(targetPatient.EmergencyContactRelation) && !string.IsNullOrEmpty(sourcePatient.EmergencyContactRelation))
                targetPatient.EmergencyContactRelation = sourcePatient.EmergencyContactRelation;

            if (string.IsNullOrEmpty(targetPatient.Allergies) && !string.IsNullOrEmpty(sourcePatient.Allergies))
                targetPatient.Allergies = sourcePatient.Allergies;

            if (string.IsNullOrEmpty(targetPatient.MedicalHistory) && !string.IsNullOrEmpty(sourcePatient.MedicalHistory))
                targetPatient.MedicalHistory = sourcePatient.MedicalHistory;

            if (string.IsNullOrEmpty(targetPatient.ExistingDiseases) && !string.IsNullOrEmpty(sourcePatient.ExistingDiseases))
                targetPatient.ExistingDiseases = sourcePatient.ExistingDiseases;

            if (string.IsNullOrEmpty(targetPatient.PreviousSurgeries) && !string.IsNullOrEmpty(sourcePatient.PreviousSurgeries))
                targetPatient.PreviousSurgeries = sourcePatient.PreviousSurgeries;

            if (string.IsNullOrEmpty(targetPatient.AbhaId) && !string.IsNullOrEmpty(sourcePatient.AbhaId))
                targetPatient.AbhaId = sourcePatient.AbhaId;

            if (string.IsNullOrEmpty(targetPatient.ProfilePictureUrl) && !string.IsNullOrEmpty(sourcePatient.ProfilePictureUrl))
                targetPatient.ProfilePictureUrl = sourcePatient.ProfilePictureUrl;

            // Soft delete source patient
            sourcePatient.Status = "Merged";
            sourcePatient.UpdatedAt = DateTime.UtcNow;

            targetPatient.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PatientResponse> GetPatientByIdAsync(string patientId)
        {
            if (!Guid.TryParse(patientId, out var patientGuid))
                return null;

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.Id == patientGuid && p.Status != "Deleted");

            if (patient == null)
                return null;

            return MapToPatientResponse(patient);
        }

        public async Task<PatientResponse> GetPatientByUHIDAsync(string uhid)
        {
            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.UHID == uhid && p.Status != "Deleted");

            if (patient == null)
                return null;

            return MapToPatientResponse(patient);
        }

        public async Task<PatientListResponse> GetPatientListAsync(GetPatientListRequest request)
        {
            var query = _context.Patients.Where(p => p.Status != "Deleted");

            if (!string.IsNullOrEmpty(request.UHID))
                query = query.Where(p => p.UHID.Contains(request.UHID));

            if (!string.IsNullOrEmpty(request.FirstName))
                query = query.Where(p => p.FirstName.Contains(request.FirstName));

            if (!string.IsNullOrEmpty(request.LastName))
                query = query.Where(p => p.LastName.Contains(request.LastName));

            if (!string.IsNullOrEmpty(request.PhoneNumber))
                query = query.Where(p => p.PhoneNumber.Contains(request.PhoneNumber));

            if (!string.IsNullOrEmpty(request.Email))
                query = query.Where(p => p.Email.Contains(request.Email));

            if (request.DateOfBirth.HasValue)
                query = query.Where(p => p.DateOfBirth.Date == request.DateOfBirth.Value.Date);

            if (!string.IsNullOrEmpty(request.BloodGroup))
                query = query.Where(p => p.BloodGroup == request.BloodGroup);

            if (!string.IsNullOrEmpty(request.Status))
                query = query.Where(p => p.Status == request.Status);

            // Apply sorting
            query = request.SortOrder?.ToLower() == "asc" 
                ? query.OrderBy(p => EF.Property<object>(p, request.SortBy))
                : query.OrderByDescending(p => EF.Property<object>(p, request.SortBy));

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var patients = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(p => MapToPatientResponse(p))
                .ToListAsync();

            return new PatientListResponse
            {
                Patients = patients,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<bool> IsUHIDUniqueAsync(string uhid)
        {
            return !await _context.Patients.AnyAsync(p => p.UHID == uhid);
        }

        public async Task<bool> IsPhoneNumberUniqueAsync(string phoneNumber, string? excludePatientId = null)
        {
            var query = _context.Patients.Where(p => p.PhoneNumber == phoneNumber);
            
            if (Guid.TryParse(excludePatientId, out var excludeGuid))
            {
                query = query.Where(p => p.Id != excludeGuid);
            }

            return !await query.AnyAsync();
        }

        public async Task<bool> IsEmailUniqueAsync(string email, string? excludePatientId = null)
        {
            if (string.IsNullOrEmpty(email))
                return true;

            var query = _context.Patients.Where(p => p.Email == email);
            
            if (Guid.TryParse(excludePatientId, out var excludeGuid))
            {
                query = query.Where(p => p.Id != excludeGuid);
            }

            return !await query.AnyAsync();
        }

        public async Task<bool> IsAbhaIdUniqueAsync(string abhaId, string? excludePatientId = null)
        {
            if (string.IsNullOrEmpty(abhaId))
                return true;

            var query = _context.Patients.Where(p => p.AbhaId == abhaId);
            
            if (Guid.TryParse(excludePatientId, out var excludeGuid))
            {
                query = query.Where(p => p.Id != excludeGuid);
            }

            return !await query.AnyAsync();
        }

        public async Task<PatientDetailResponse> GetPatientDetailAsync(string patientId)
        {
            if (!Guid.TryParse(patientId, out var patientGuid))
                return null;

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.Id == patientGuid && p.Status != "Deleted");

            if (patient == null)
                return null;

            var visits = await _context.PatientVisits
                .Where(v => v.PatientId == patientGuid)
                .OrderByDescending(v => v.VisitDate)
                .Take(10)
                .Select(v => new PatientVisitSummary
                {
                    VisitId = v.Id.ToString(),
                    VisitDate = v.VisitDate,
                    VisitType = v.VisitType,
                    Department = v.Department != null ? v.Department.Name : string.Empty,
                    Doctor = v.Doctor != null ? $"{v.Doctor.FirstName} {v.Doctor.LastName}" : string.Empty,
                    Status = v.Status
                })
                .ToListAsync();

            var allergies = new List<string>();
            if (!string.IsNullOrEmpty(patient.Allergies))
                allergies = patient.Allergies.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(a => a.Trim()).ToList();

            var medications = new List<string>(); // TODO: Get from prescriptions
            var conditions = new List<string>();
            if (!string.IsNullOrEmpty(patient.ExistingDiseases))
                conditions = patient.ExistingDiseases.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(c => c.Trim()).ToList();

            return new PatientDetailResponse
            {
                Patient = MapToPatientResponse(await _context.Patients.FindAsync(Guid.Parse(patientId))),
                RecentVisits = visits,
                Allergies = allergies,
                Medications = medications,
                Conditions = conditions
            };
        }

        public async Task<List<PatientVisitSummary>> GetPatientVisitsAsync(string patientId, int pageNumber = 1, int pageSize = 20)
        {
            if (!Guid.TryParse(patientId, out var patientGuid))
                return new List<PatientVisitSummary>();

            return await _context.PatientVisits
                .Where(v => v.PatientId == patientGuid)
                .OrderByDescending(v => v.VisitDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(v => new PatientVisitSummary
                {
                    VisitId = v.Id.ToString(),
                    VisitDate = v.VisitDate,
                    VisitType = v.VisitType,
                    Department = v.Department != null ? v.Department.Name : string.Empty,
                    Doctor = v.Doctor != null ? $"{v.Doctor.FirstName} {v.Doctor.LastName}" : string.Empty,
                    Status = v.Status
                })
                .ToListAsync();
        }

        public async Task<List<string>> GetPatientAllergiesAsync(string patientId)
        {
            if (!Guid.TryParse(patientId, out var patientGuid))
                return new List<string>();

            var patient = await _context.Patients.FindAsync(Guid.Parse(patientId));
            if (patient == null || string.IsNullOrEmpty(patient.Allergies))
                return new List<string>();

            return patient.Allergies.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(a => a.Trim())
                .ToList();
        }

        public async Task<List<string>> GetPatientMedicationsAsync(string patientId)
        {
            if (!Guid.TryParse(patientId, out var patientGuid))
                return new List<string>();

            return await _context.Prescriptions
                .Where(p => p.PatientId == patientGuid && p.Status == "Active")
                .SelectMany(p => p.PrescriptionItems.Select(pi => pi.Medicine.Name))
                .Distinct()
                .ToListAsync();
        }

        public async Task<List<string>> GetPatientConditionsAsync(string patientId)
        {
            if (!Guid.TryParse(patientId, out var patientGuid))
                return new List<string>();

            var patient = await _context.Patients.FindAsync(Guid.Parse(patientId));
            if (patient == null || string.IsNullOrEmpty(patient.ExistingDiseases))
                return new List<string>();

            return patient.ExistingDiseases.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(c => c.Trim())
                .ToList();
        }

        private PatientResponse MapToPatientResponse(Patient patient)
        {
            return new PatientResponse
            {
                Id = patient.Id.ToString(),
                UHID = patient.UHID,
                FirstName = patient.FirstName,
                MiddleName = patient.MiddleName,
                LastName = patient.LastName,
                FullName = $"{patient.FirstName} {patient.MiddleName} {patient.LastName}".Replace("  ", " ").Trim(),
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                BloodGroup = patient.BloodGroup,
                MaritalStatus = patient.MaritalStatus,
                Nationality = patient.Nationality,
                Address = patient.Address,
                PhoneNumber = patient.PhoneNumber,
                Email = patient.Email,
                EmergencyContactName = patient.EmergencyContactName,
                EmergencyContactPhone = patient.EmergencyContactPhone,
                EmergencyContactRelation = patient.EmergencyContactRelation,
                BloodGroup = patient.BloodGroup,
                Allergies = patient.Allergies,
                MedicalHistory = patient.MedicalHistory,
                ExistingDiseases = patient.ExistingDiseases,
                PreviousSurgeries = patient.PreviousSurgeries,
                AbhaId = patient.AbhaId,
                ProfilePictureUrl = patient.ProfilePictureUrl,
                CreatedAt = patient.CreatedAt,
                Status = patient.Status
            };
        }
    }
}
