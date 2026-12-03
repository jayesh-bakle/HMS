using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.IPD.DTOs
{
    public class CreateAdmissionRequest
    {
        [Required]
        public string PatientId { get; set; } = string.Empty;

        [Required]
        public string WardId { get; set; } = string.Empty;

        [Required]
        public string DoctorId { get; set; } = string.Empty;

        public DateTime AdmissionDate { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string AdmissionType { get; set; } = string.Empty; // Emergency, Planned, Transfer

        [MaxLength(50)]
        public string Status { get; set; } = "Admitted"; // Admitted, Discharged, Transferred

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;

        public List<CreateAdmissionItemRequest> Items { get; set; } = new();
    }

    public class CreateAdmissionItemRequest
    {
        [Required]
        [MaxLength(50)]
        public string ItemType { get; set; } = string.Empty; // Room, Bed, Service, Medicine, Procedure

        [Required]
        public string ItemId { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;

        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal DiscountAmount { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal TaxAmount { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; } = 0;
    }

    public class UpdateAdmissionRequest
    {
        [Required]
        public string AdmissionId { get; set; } = string.Empty;

        public string WardId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public DateTime? DischargeDate { get; set; }
        public string Status { get; set; } = string.Empty; // Admitted, Discharged, Transferred
        public string Notes { get; set; } = string.Empty;
    }

    public class DischargePatientRequest
    {
        [Required]
        public string AdmissionId { get; set; } = string.Empty;

        [Required]
        public DateTime DischargeDate { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string DischargeType { get; set; } = string.Empty; // Normal, Transfer, Death, LAMA, Referral

        [MaxLength(500)]
        public string DischargeSummary { get; set; } = string.Empty;

        [MaxLength(500)]
        public string DischargeInstructions { get; set; } = string.Empty;

        [MaxLength(50)]
        public string DischargeCondition { get; set; } = string.Empty; // Stable, Improved, Critical, Death
    }

    public class TransferPatientRequest
    {
        [Required]
        public string AdmissionId { get; set; } = string.Empty;

        [Required]
        public string FromWardId { get; set; } = string.Empty;

        [Required]
        public string ToWardId { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;
    }

    public class CreateBedRequest
    {
        [Required]
        public string WardId { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string BedNumber { get; set; } = string.Empty;

        [MaxLength(50)]
        public string BedType { get; set; } = string.Empty; // General, ICU, NICU, Isolation, VIP, etc.

        [MaxLength(50)]
        public string BedStatus { get; set; } = "Available"; // Available, Occupied, Reserved, Maintenance, Closed
    }

    public class UpdateBedRequest
    {
        [Required]
        public string BedId { get; set; } = string.Empty;

        [MaxLength(50)]
        public string BedNumber { get; set; } = string.Empty;

        [MaxLength(50)]
        public string BedType { get; set; } = string.Empty;

        [MaxLength(50)]
        public string BedStatus { get; set; } = string.Empty;
    }

    public class AssignBedRequest
    {
        [Required]
        public string BedId { get; set; } = string.Empty;

        [Required]
        public string AdmissionId { get; set; } = string.Empty;
    }

    public class ReleaseBedRequest
    {
        [Required]
        public string BedId { get; set; } = string.Empty;
    }

    public class AdmissionResponse
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string PatientUHID { get; set; } = string.Empty;
        public string WardId { get; set; } = string.Empty;
        public string WardName { get; set; } = string.Empty;
        public string BedId { get; set; } = string.Empty;
        public string BedNumber { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime AdmissionDate { get; set; }
        public DateTime? DischargeDate { get; set; }
        public string AdmissionType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public List<AdmissionItemResponse> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class AdmissionItemResponse
    {
        public string Id { get; set; } = string.Empty;
        public string AdmissionId { get; set; } = string.Empty;
        public string ItemType { get; set; } = string.Empty;
        public string ItemId { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class AdmissionListResponse
    {
        public List<AdmissionResponse> Admissions { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class AdmissionSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string WardId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public DateTime? AdmissionDateFrom { get; set; }
        public DateTime? AdmissionDateTo { get; set; }
        public string Status { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "AdmissionDate";
        public string SortOrder { get; set; } = "desc";
    }

    public class BedResponse
    {
        public string Id { get; set; } = string.Empty;
        public string WardId { get; set; } = string.Empty;
        public string WardName { get; set; } = string.Empty;
        public string BedNumber { get; set; } = string.Empty;
        public string BedType { get; set; } = string.Empty;
        public string BedStatus { get; set; } = string.Empty;
        public string AdmissionId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string PatientUHID { get; set; } = string.Empty;
    }

    public class BedListResponse
    {
        public List<BedResponse> Beds { get; set; } = new();
        public int TotalCount { get; set; }
        public int AvailableCount { get; set; }
        public int OccupiedCount { get; set; }
        public int ReservedCount { get; set; }
        public int MaintenanceCount { get; set; }
    }

    public class WardResponse
    {
        public string Id { get; set; } = string.Empty;
        public string DepartmentId { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string WardType { get; set; } = string.Empty;
        public int TotalBeds { get; set; }
        public int OccupiedBeds { get; set; }
        public int AvailableBeds { get; set; }
        public int ReservedBeds { get; set; }
        public int MaintenanceBeds { get; set; }
    }

    public class WardListResponse
    {
        public List<WardResponse> Wards { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class AdmissionSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string WardId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public DateTime? AdmissionDateFrom { get; set; }
        public DateTime? AdmissionDateTo { get; set; }
        public string Status { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "AdmissionDate";
        public string SortOrder { get; set; } = "desc";
    }

    public class WardSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string DepartmentId { get; set; } = string.Empty;
        public string WardType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "Name";
        public string SortOrder { get; set; } = "asc";
    }

    public class BedSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string WardId { get; set; } = string.Empty;
        public string BedType { get; set; } = string.Empty;
        public string BedStatus { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "BedNumber";
        public string SortOrder { get; set; } = "asc";
    }

    public class DischargeSummaryResponse
    {
        public string AdmissionId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string PatientUHID { get; set; } = string.Empty;
        public DateTime AdmissionDate { get; set; }
        public DateTime DischargeDate { get; set; }
        public string AdmissionType { get; set; } = string.Empty;
        public string DischargeType { get; set; } = string.Empty;
        public string DischargeSummary { get; set; } = string.Empty;
        public string DischargeInstructions { get; set; } = string.Empty;
        public string DischargeCondition { get; set; } = string.Empty;
        public string AttendingDoctor { get; set; } = string.Empty;
        public List<DischargeItemResponse> Items { get; set; } = new();
    }

    public class DischargeItemResponse
    {
        public string ItemType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class WardOccupancyReportResponse
    {
        public List<WardOccupancyResponse> Wards { get; set; } = new();
        public int TotalBeds { get; set; }
        public int OccupiedBeds { get; set; }
        public int AvailableBeds { get; set; }
        public decimal OccupancyRate { get; set; }
    }

    public class WardOccupancyResponse
    {
        public string WardId { get; set; } = string.Empty;
        public string WardName { get; set; } = string.Empty;
        public string WardType { get; set; } = string.Empty;
        public int TotalBeds { get; set; }
        public int OccupiedBeds { get; set; }
        public int AvailableBeds { get; set; }
        public int ReservedBeds { get; set; }
        public int MaintenanceBeds { get; set; }
        public decimal OccupancyRate { get; set; }
    }
}
