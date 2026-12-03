using MediCore.Application.Features.Clinical.DTOs;
using MediCore.Application.Features.Clinical.Interfaces;
using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System;

namespace MediCore.Application.Features.Clinical.Services
{
    public class ClinicalService : IClinicalService
    {
        private readonly IApplicationDbContext _context;

        public ClinicalService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateClinicalNoteAsync(CreateClinicalNoteRequest request)
        {
            var clinicalNote = new ClinicalNote
            {
                Id = Guid.NewGuid(),
                PatientId = Guid.Parse(request.PatientId),
                DoctorId = Guid.Parse(request.DoctorId),
                AppointmentId = Guid.Parse(request.AppointmentId),
                Title = request.Title,
                Content = request.Content,
                Tags = request.Tags != null ? string.Join(",", request.Tags) : string.Empty,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty, // TODO: Get from current user context
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = Guid.Empty,
                Status = "Active"
            };

            _context.ClinicalNotes.Add(clinicalNote);
            await _context.SaveChangesAsync();

            return clinicalNote.Id.ToString();
        }

        public async Task<bool> UpdateClinicalNoteAsync(UpdateClinicalNoteRequest request)
        {
            if (!Guid.TryParse(request.ClinicalNoteId, out var clinicalNoteId))
                return false;

            var clinicalNote = await _context.ClinicalNotes.FindAsync(Guid.Parse(request.ClinicalNoteId));
            if (clinicalNote == null)
                return false;

            if (!string.IsNullOrEmpty(request.Title))
                clinicalNote.Title = request.Title;
            if (!string.IsNullOrEmpty(request.Content))
                clinicalNote.Content = request.Content;
            if (request.Tags != null)
                clinicalNote.Tags = string.Join(",", request.Tags);

            clinicalNote.UpdatedAt = DateTime.UtcNow;
            clinicalNote.UpdatedBy = Guid.Empty; // TODO: Get from current user context

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteClinicalNoteAsync(string clinicalNoteId)
        {
            if (!Guid.TryParse(clinicalNoteId, out var clinicalNoteGuid))
                return false;

            var clinicalNote = await _context.ClinicalNotes.FindAsync(clinicalNoteGuid);
            if (clinicalNote == null)
                return false;

            clinicalNote.Status = "Deleted";
            clinicalNote.UpdatedAt = DateTime.UtcNow;
            clinicalNote.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ClinicalNoteResponse> GetClinicalNoteByIdAsync(string clinicalNoteId)
        {
            if (!Guid.TryParse(clinicalNoteId, out var clinicalNoteGuid))
                return null;

            var clinicalNote = await _context.ClinicalNotes
                .FirstOrDefaultAsync(c => c.Id == clinicalNoteGuid && c.Status != "Deleted");

            if (clinicalNote == null)
                return null;

            return MapToClinicalNoteResponse(clinicalNote);
        }

        public async Task<ClinicalNoteListResponse> GetClinicalNotesByPatientAsync(string patientId, DateTime? dateFrom, DateTime? dateTo, string status, List<string> tags, int pageNumber, int pageSize, string sortBy, string sortOrder)
        {
            if (!Guid.TryParse(patientId, out var patientGuid))
                return new ClinicalNoteListResponse();

            var query = _context.ClinicalNotes
                .Where(c => c.PatientId == patientGuid && c.Status != "Deleted");

            if (dateFrom.HasValue)
                query = query.Where(c => c.CreatedAt >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(c => c.CreatedAt <= dateTo.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(c => c.Status == status);

            if (tags != null && tags.Count > 0)
            {
                foreach (var tag in tags)
                {
                    query = query.Where(c => c.Tags.Contains(tag));
                }
            }

            // Apply sorting
            query = sortOrder?.ToLower() == "asc"
                ? query.OrderBy(c => EF.Property<object>(c, sortBy))
                : query.OrderByDescending(c => EF.Property<object>(c, sortBy));

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var clinicalNotes = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => MapToClinicalNoteResponse(c))
                .ToListAsync();

            return new ClinicalNoteListResponse
            {
                ClinicalNotes = clinicalNotes,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public async Task<ClinicalNoteListResponse> GetClinicalNotesByDoctorAsync(string doctorId, DateTime? dateFrom, DateTime? dateTo, string status, int pageNumber, int pageSize, string sortBy, string sortOrder)
        {
            if (!Guid.TryParse(doctorId, out var doctorGuid))
                return new ClinicalNoteListResponse();

            var query = _context.ClinicalNotes
                .Where(c => c.DoctorId == doctorGuid && c.Status != "Deleted");

            if (dateFrom.HasValue)
                query = query.Where(c => c.CreatedAt >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(c => c.CreatedAt <= dateTo.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(c => c.Status == status);

            // Apply sorting
            query = sortOrder?.ToLower() == "asc"
                ? query.OrderBy(c => EF.Property<object>(c, sortBy))
                : query.OrderByDescending(c => EF.Property<object>(c, sortBy));

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var clinicalNotes = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => MapToClinicalNoteResponse(c))
                .ToListAsync();

            return new ClinicalNoteListResponse
            {
                ClinicalNotes = clinicalNotes,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public async Task<ClinicalNoteListResponse> SearchClinicalNotesAsync(string searchTerm, string patientId, string doctorId, DateTime? dateFrom, DateTime? dateTo, string status, List<string> tags, int pageNumber, int pageSize, string sortBy, string sortOrder)
        {
            var query = _context.ClinicalNotes.Where(c => c.Status != "Deleted");

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(c => c.Title.Contains(searchTerm) || c.Content.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(patientId) && Guid.TryParse(patientId, out var patientGuid))
                query = query.Where(c => c.PatientId == patientGuid);

            if (!string.IsNullOrEmpty(doctorId) && Guid.TryParse(doctorId, out var doctorGuid))
                query = query.Where(c => c.DoctorId == doctorGuid);

            if (dateFrom.HasValue)
                query = query.Where(c => c.CreatedAt >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(c => c.CreatedAt <= dateTo.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(c => c.Status == status);

            // Apply sorting
            query = sortOrder?.ToLower() == "asc"
                ? query.OrderBy(c => EF.Property<object>(c, sortBy))
                : query.OrderByDescending(c => EF.Property<object>(c, sortBy));

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var clinicalNotes = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => MapToClinicalNoteResponse(c))
                .ToListAsync();

            return new ClinicalNoteListResponse
            {
                ClinicalNotes = clinicalNotes,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public async Task<string> CreatePrescriptionAsync(CreatePrescriptionRequest request)
        {
            var prescription = new Prescription
            {
                Id = Guid.NewGuid(),
                PatientId = Guid.Parse(request.PatientId),
                DoctorId = Guid.Parse(request.DoctorId),
                AppointmentId = Guid.Parse(request.AppointmentId),
                PrescriptionDate = request.PrescriptionDate,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = Guid.Empty,
                Status = "Active"
            };

            _context.Prescriptions.Add(prescription);

            if (request.Items != null)
            {
                foreach (var item in request.Items)
                {
                    var prescriptionItem = new PrescriptionItem
                    {
                        Id = Guid.NewGuid(),
                        PrescriptionId = prescription.Id,
                        MedicineId = Guid.Parse(item.MedicineId),
                        Dosage = item.Dosage,
                        Frequency = item.Frequency,
                        Duration = item.Duration,
                        Instructions = item.Instructions
                    };
                    prescription.PrescriptionItems.Add(prescriptionItem);
                }
            }

            _context.Prescriptions.Add(prescription);
            await _context.SaveChangesAsync();

            return prescription.Id.ToString();
        }

        public async Task<bool> UpdatePrescriptionAsync(UpdatePrescriptionRequest request)
        {
            if (!Guid.TryParse(request.PrescriptionId, out var prescriptionId))
                return false;

            var prescription = await _context.Prescriptions.FindAsync(Guid.Parse(request.PrescriptionId));
            if (prescription == null)
                return false;

            if (request.PrescriptionDate.HasValue)
                prescription.PrescriptionDate = request.PrescriptionDate.Value;

            if (!string.IsNullOrEmpty(request.Notes))
                prescription.Notes = request.Notes;

            if (request.Items != null)
            {
                // Remove existing items
                _context.PrescriptionItems.RemoveRange(prescription.PrescriptionItems);

                if (prescription.PrescriptionItems != null)
                {
                    foreach (var item in request.Items)
                    {
                        var prescriptionItem = new PrescriptionItem
                        {
                            Id = Guid.NewGuid(),
                            PrescriptionId = prescription.Id,
                            MedicineId = Guid.Parse(item.MedicineId),
                            Dosage = item.Dosage,
                            Frequency = item.Frequency,
                            Duration = item.Duration,
                            Instructions = item.Instructions
                        };
                        prescription.PrescriptionItems.Add(prescriptionItem);
                    }
                }
            }

            prescription.UpdatedAt = DateTime.UtcNow;
            prescription.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePrescriptionAsync(string prescriptionId)
        {
            if (!Guid.TryParse(prescriptionId, out var prescriptionGuid))
                return false;

            var prescription = await _context.Prescriptions.FindAsync(prescriptionGuid);
            if (prescription == null)
                return false;

            prescription.Status = "Deleted";
            prescription.UpdatedAt = DateTime.UtcNow;
            prescription.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PrescriptionResponse> GetPrescriptionByIdAsync(string prescriptionId)
        {
            if (!Guid.TryParse(prescriptionId, out var prescriptionGuid))
                return null;

            var prescription = await _context.Prescriptions
                .Include(p => p.PrescriptionItems)
                    .ThenInclude(pi => pi.Medicine)
                .FirstOrDefaultAsync(p => p.Id == prescriptionGuid && p.Status != "Deleted");

            if (prescription == null)
                return null;

            return MapToPrescriptionResponse(prescription);
        }

        public async Task<PrescriptionListResponse> GetPrescriptionsByPatientAsync(string patientId, DateTime? dateFrom, DateTime? dateTo, string status, int pageNumber, int pageSize, string sortBy, string sortOrder)
        {
            if (!Guid.TryParse(patientId, out var patientGuid))
                return new PrescriptionListResponse();

            var query = _context.Prescriptions
                .Where(p => p.PatientId == patientGuid && p.Status != "Deleted");

            if (dateFrom.HasValue)
                query = query.Where(p => p.PrescriptionDate >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(p => p.PrescriptionDate <= dateTo.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(p => p.Status == status);

            // Apply sorting
            query = sortOrder?.ToLower() == "asc"
                ? query.OrderBy(p => EF.Property<object>(p, sortBy))
                : query.OrderByDescending(p => EF.Property<object>(p, sortBy));

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var prescriptions = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => MapToPrescriptionResponse(p))
                .ToListAsync();

            return new PrescriptionListResponse
            {
                Prescriptions = prescriptions,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public async Task<PrescriptionListResponse> GetPrescriptionsByDoctorAsync(string doctorId, DateTime? dateFrom, DateTime? dateTo, string status, int pageNumber, int pageSize, string sortBy, string sortOrder)
        {
            if (!Guid.TryParse(doctorId, out var doctorGuid))
                return new PrescriptionListResponse();

            var query = _context.Prescriptions
                .Where(p => p.DoctorId == doctorGuid && p.Status != "Deleted");

            if (dateFrom.HasValue)
                query = query.Where(p => p.PrescriptionDate >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(p => p.PrescriptionDate <= dateTo.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(p => p.Status == status);

            // Apply sorting
            query = sortOrder?.ToLower() == "asc"
                ? query.OrderBy(p => EF.Property<object>(p, sortBy))
                : query.OrderByDescending(p => EF.Property<object>(p, sortBy));

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var prescriptions = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => MapToPrescriptionResponse(p))
                .ToListAsync();

            return new PrescriptionListResponse
            {
                Prescriptions = prescriptions,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public async Task<string> CreateClinicalAmendmentAsync(CreateClinicalAmendmentRequest request)
        {
            var amendment = new ClinicalAmendment
            {
                Id = Guid.NewGuid(),
                OriginalClinicalNoteId = Guid.Parse(request.OriginalClinicalNoteId),
                AmendedBy = Guid.Parse(request.AmendedBy),
                OriginalContent = request.OriginalContent,
                AmendedContent = request.AmendedContent,
                AmendmentDate = DateTime.UtcNow,
                Reason = request.Reason,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Parse(request.AmendedBy)
            };

            _context.ClinicalAmendments.Add(amendment);
            await _context.SaveChangesAsync();

            return amendment.Id.ToString();
        }

        public async Task<bool> ApproveClinicalAmendmentAsync(string amendmentId, string approvedBy)
        {
            if (!Guid.TryParse(amendmentId, out var amendmentGuid))
                return false;

            var amendment = await _context.ClinicalAmendments.FindAsync(Guid.Parse(amendmentId));
            if (amendment == null)
                return false;

            amendment.Status = "Approved";
            amendment.ApprovedAt = DateTime.UtcNow;
            amendment.ApprovedBy = Guid.Parse(approvedBy);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RejectClinicalAmendmentAsync(string amendmentId, string rejectedBy, string reason)
        {
            if (!Guid.TryParse(amendmentId, out var amendmentGuid))
                return false;

            var amendment = await _context.ClinicalAmendments.FindAsync(Guid.Parse(amendmentId));
            if (amendment == null)
                return false;

            amendment.Status = "Rejected";
            amendment.ApprovedAt = DateTime.UtcNow;
            amendment.ApprovedBy = Guid.Parse(rejectedBy);
            amendment.Reason = reason; // Reuse Reason field for rejection reason

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ClinicalAmendmentListResponse> GetClinicalAmendmentsAsync(string clinicalNoteId, string status, int pageNumber, int pageSize)
        {
            if (!Guid.TryParse(clinicalNoteId, out var clinicalNoteGuid))
                return new ClinicalAmendmentListResponse();

            var query = _context.ClinicalAmendments
                .Where(c => c.OriginalClinicalNoteId == clinicalNoteGuid);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(c => c.Status == status);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var amendments = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => MapToClinicalAmendmentResponse(c))
                .ToListAsync();

            return new ClinicalAmendmentListResponse
            {
                Amendments = amendments,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public async Task<ClinicalAmendmentListResponse> GetClinicalAmendmentsByNoteAsync(string clinicalNoteId, string status, int pageNumber, int pageSize)
        {
            if (!Guid.TryParse(clinicalNoteId, out var clinicalNoteGuid))
                return new ClinicalAmendmentListResponse();

            var query = _context.ClinicalAmendments
                .Where(c => c.OriginalClinicalNoteId == clinicalNoteGuid);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(c => c.Status == status);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var amendments = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => MapToClinicalAmendmentResponse(c))
                .ToListAsync();

            return new ClinicalAmendmentListResponse
            {
                Amendments = amendments,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        private ClinicalNoteResponse MapToClinicalNoteResponse(ClinicalNote clinicalNote)
        {
            var tags = new List<string>();
            if (!string.IsNullOrEmpty(clinicalNote.Tags))
                tags = clinicalNote.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

            return new ClinicalNoteResponse
            {
                Id = clinicalNote.Id.ToString(),
                PatientId = clinicalNote.PatientId.ToString(),
                PatientName = string.Empty, // Would need to join with Patient
                DoctorId = clinicalNote.DoctorId.ToString(),
                DoctorName = string.Empty, // Would need to join with Doctor
                AppointmentId = clinicalNote.AppointmentId.ToString(),
                Title = clinicalNote.Title,
                Content = clinicalNote.Content,
                Tags = tags,
                CreatedAt = clinicalNote.CreatedAt,
                CreatedBy = clinicalNote.CreatedBy.ToString(),
                UpdatedAt = clinicalNote.UpdatedAt,
                UpdatedBy = clinicalNote.UpdatedBy.ToString(),
                Status = clinicalNote.Status
            };
        }

        private PrescriptionResponse MapToPrescriptionResponse(Prescription prescription)
        {
            var items = new List<PrescriptionItemResponse>();
            if (prescription.PrescriptionItems != null)
            {
                foreach (var item in prescription.PrescriptionItems)
                {
                    items.Add(new PrescriptionItemResponse
                    {
                        Id = item.Id.ToString(),
                        MedicineId = item.MedicineId.ToString(),
                        MedicineName = item.Medicine?.Name ?? string.Empty,
                        Dosage = item.Dosage,
                        Frequency = item.Frequency,
                        Duration = item.Duration,
                        Instructions = item.Instructions
                    });
                }
            }

            return new PrescriptionResponse
            {
                Id = prescription.Id.ToString(),
                PatientId = prescription.PatientId.ToString(),
                PatientName = string.Empty, // Would need to join with Patient
                DoctorId = prescription.DoctorId.ToString(),
                DoctorName = string.Empty, // Would need to join with Doctor
                AppointmentId = prescription.AppointmentId.ToString(),
                PrescriptionDate = prescription.PrescriptionDate,
                Notes = prescription.Notes,
                Items = items,
                CreatedAt = prescription.CreatedAt,
                CreatedBy = prescription.CreatedBy.ToString(),
                Status = prescription.Status
            };
        }

        private ClinicalAmendmentResponse MapToClinicalAmendmentResponse(ClinicalAmendment amendment)
        {
            return new ClinicalAmendmentResponse
            {
                Id = amendment.Id.ToString(),
                OriginalClinicalNoteId = amendment.OriginalClinicalNoteId.ToString(),
                AmendedBy = amendment.AmendedBy.ToString(),
                OriginalContent = amendment.OriginalContent,
                AmendedContent = amendment.AmendedContent,
                AmendmentDate = amendment.AmendmentDate,
                Reason = amendment.Reason,
                Status = amendment.Status,
                ApprovedAt = amendment.ApprovedAt,
                ApprovedBy = amendment.ApprovedBy?.ToString() ?? string.Empty
            };
        }
    }
}
