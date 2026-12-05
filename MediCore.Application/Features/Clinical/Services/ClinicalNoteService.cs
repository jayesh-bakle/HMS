using MediCore.Application.Common.Interfaces;
using MediCore.Application.Features.Clinical.DTOs;
using MediCore.Application.Features.Clinical.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Services
{
    public class ClinicalNoteService : IClinicalNoteService
    {
        private readonly IApplicationDbContext _context;
        public ClinicalNoteService(IApplicationDbContext context) { _context = context; }

        public async Task<ClinicalNoteResponse> CreateClinicalNoteAsync(CreateClinicalNoteRequest request)
        {
            var note = new ClinicalNote
            {
                PatientId = Guid.Parse(request.PatientId),
                AppointmentId = string.IsNullOrWhiteSpace(request.AppointmentId) ? null : Guid.Parse(request.AppointmentId),
                Title = request.Title,
                Content = request.Content,
                Status = request.Status,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.NewGuid(),
            };
            _context.ClinicalNotes.Add(note);
            await _context.SaveChangesAsync();
            return await GetClinicalNoteByIdAsync(note.Id.ToString()) ?? throw new InvalidOperationException("Failed to create clinical note");
        }

        public async Task<ClinicalNoteResponse?> GetClinicalNoteByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var note = await _context.ClinicalNotes.Include(n => n.Patient).FirstOrDefaultAsync(n => n.Id == guid);
            if (note == null) return null;
            return MapToResponse(note);
        }

        public async Task<ClinicalNoteResponse?> UpdateClinicalNoteAsync(string id, UpdateClinicalNoteRequest request)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var note = await _context.ClinicalNotes.FirstOrDefaultAsync(n => n.Id == guid);
            if (note == null) return null;
            note.Title = request.Title;
            note.Content = request.Content;
            note.Status = request.Status;
            note.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return await GetClinicalNoteByIdAsync(id);
        }

        public async Task<bool> DeleteClinicalNoteAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return false;
            var note = await _context.ClinicalNotes.FirstOrDefaultAsync(n => n.Id == guid);
            if (note == null) return false;
            _context.ClinicalNotes.Remove(note);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ClinicalNoteListResponse> GetClinicalNotesAsync(ClinicalNoteSearchRequest request)
        {
            var query = _context.ClinicalNotes.Include(n => n.Patient).AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.PatientId) && Guid.TryParse(request.PatientId, out var pid))
                query = query.Where(n => n.PatientId == pid);
            var total = await query.CountAsync();
            var items = await query.Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize).ToListAsync();
            return new ClinicalNoteListResponse
            {
                ClinicalNotes = items.Select(MapToResponse).ToList(),
                TotalCount = total
            };
        }

        public async Task<ClinicalAmendmentResponse> CreateClinicalAmendmentAsync(CreateClinicalAmendmentRequest request)
        {
            var amendment = new ClinicalAmendment
            {
                OriginalClinicalNoteId = Guid.Parse(request.OriginalClinicalNoteId),
                AmendedBy = Guid.Parse(request.AmendedBy),
                OriginalContent = request.OriginalContent,
                AmendedContent = request.AmendedContent,
                Reason = request.Reason,
                Status = "Pending",
                AmendmentDate = DateTime.UtcNow
            };
            _context.ClinicalAmendments.Add(amendment);
            await _context.SaveChangesAsync();
            return new ClinicalAmendmentResponse
            {
                Id = amendment.Id.ToString(),
                OriginalClinicalNoteId = amendment.OriginalClinicalNoteId.ToString(),
                AmendedBy = amendment.AmendedBy.ToString(),
                OriginalContent = amendment.OriginalContent,
                AmendedContent = amendment.AmendedContent,
                Reason = amendment.Reason,
                Status = amendment.Status,
                AmendmentDate = amendment.AmendmentDate
            };
        }

        private static ClinicalNoteResponse MapToResponse(ClinicalNote note)
        {
            return new ClinicalNoteResponse
            {
                Id = note.Id.ToString(),
                PatientId = note.PatientId.ToString(),
                PatientName = note.Patient != null ? $"{note.Patient.FirstName} {note.Patient.LastName}" : string.Empty,
                AppointmentId = note.AppointmentId?.ToString(),
                Title = note.Title,
                Content = note.Content,
                Status = note.Status,
                CreatedAt = note.CreatedAt,
                CreatedBy = note.CreatedBy.ToString(),
                UpdatedAt = note.UpdatedAt
            };
        }
    }
}
