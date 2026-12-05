using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.Clinical.DTOs
{
    public class CreateClinicalNoteRequest
    {
        [Required] public string PatientId { get; set; } = string.Empty;
        public string? AppointmentId { get; set; }
        [Required][MaxLength(500)] public string Title { get; set; } = string.Empty;
        [Required] public string Content { get; set; } = string.Empty;
        [MaxLength(50)] public string Status { get; set; } = "Active";
    }
    public class UpdateClinicalNoteRequest
    {
        [Required] public string ClinicalNoteId { get; set; } = string.Empty;
        [Required][MaxLength(500)] public string Title { get; set; } = string.Empty;
        [Required] public string Content { get; set; } = string.Empty;
        [MaxLength(50)] public string Status { get; set; } = string.Empty;
    }
    public class ClinicalNoteResponse
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string? AppointmentId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
    }
    public class ClinicalNoteListResponse
    {
        public List<ClinicalNoteResponse> ClinicalNotes { get; set; } = new();
        public int TotalCount { get; set; }
    }
    public class ClinicalNoteSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
    public class CreateClinicalAmendmentRequest
    {
        [Required] public string OriginalClinicalNoteId { get; set; } = string.Empty;
        [Required] public string AmendedBy { get; set; } = string.Empty;
        [Required] public string OriginalContent { get; set; } = string.Empty;
        [Required] public string AmendedContent { get; set; } = string.Empty;
        [MaxLength(500)] public string Reason { get; set; } = string.Empty;
    }
    public class ClinicalAmendmentResponse
    {
        public string Id { get; set; } = string.Empty;
        public string OriginalClinicalNoteId { get; set; } = string.Empty;
        public string AmendedBy { get; set; } = string.Empty;
        public string OriginalContent { get; set; } = string.Empty;
        public string AmendedContent { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime AmendmentDate { get; set; }
    }
}
