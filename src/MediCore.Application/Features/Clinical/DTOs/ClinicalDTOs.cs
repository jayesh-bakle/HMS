using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.Clinical.DTOs
{
    public class CreateClinicalNoteRequest
    {
        [Required]
        public string PatientId { get; set; } = string.Empty;

        [Required]
        public string DoctorId { get; set; } = string.Empty;

        [Required]
        public string AppointmentId { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public List<string> Tags { get; set; } = new();
    }

    public class UpdateClinicalNoteRequest
    {
        [Required]
        public string ClinicalNoteId { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public List<string> Tags { get; set; } = new();
    }

    public class CreatePrescriptionRequest
    {
        [Required]
        public string PatientId { get; set; } = string.Empty;

        [Required]
        public string DoctorId { get; set; } = string.Empty;

        [Required]
        public string AppointmentId { get; set; } = string.Empty;

        public DateTime PrescriptionDate { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;

        public List<PrescriptionItemRequest> Items { get; set; } = new();
    }

    public class PrescriptionItemRequest
    {
        [Required]
        public string MedicineId { get; set; } = string.Empty;

        [Required]
        public string Dosage { get; set; } = string.Empty;

        [Required]
        public string Frequency { get; set; } = string.Empty;

        [Required]
        public string Duration { get; set; } = string.Empty;

        public string Instructions { get; set; } = string.Empty;
    }

    public class UpdatePrescriptionRequest
    {
        [Required]
        public string PrescriptionId { get; set; } = string.Empty;

        public DateTime? PrescriptionDate { get; set; }

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;

        public List<PrescriptionItemRequest> Items { get; set; } = new();
    }

    public class CreateClinicalAmendmentRequest
    {
        [Required]
        public string OriginalClinicalNoteId { get; set; } = string.Empty;

        [Required]
        public string AmendedBy { get; set; } = string.Empty;

        [Required]
        public string OriginalContent { get; set; } = string.Empty;

        [Required]
        public string AmendedContent { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;
    }

    public class ClinicalNoteResponse
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string AppointmentId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class ClinicalNoteListResponse
    {
        public List<ClinicalNoteResponse> ClinicalNotes { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class PrescriptionResponse
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string AppointmentId { get; set; } = string.Empty;
        public DateTime PrescriptionDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public List<PrescriptionItemResponse> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class PrescriptionItemResponse
    {
        public string Id { get; set; } = string.Empty;
        public string MedicineId { get; set; } = string.Empty;
        public string MedicineName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Instructions { get; set; } = string.Empty;
    }

    public class PrescriptionListResponse
    {
        public List<PrescriptionResponse> Prescriptions { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class ClinicalAmendmentResponse
    {
        public string Id { get; set; } = string.Empty;
        public string OriginalClinicalNoteId { get; set; } = string.Empty;
        public string AmendedBy { get; set; } = string.Empty;
        public string OriginalContent { get; set; } = string.Empty;
        public string AmendedContent { get; set; } = string.Empty;
        public DateTime AmendmentDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? ApprovedAt { get; set; }
        public string ApprovedBy { get; set; } = string.Empty;
    }

    public class ClinicalAmendmentListResponse
    {
        public List<ClinicalAmendmentResponse> Amendments { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class ClinicalNoteSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new();
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "CreatedAt";
        public string SortOrder { get; set; } = "desc";
    }

    public class PrescriptionSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string Status { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "PrescriptionDate";
        public string SortOrder { get; set; } = "desc";
    }
}
