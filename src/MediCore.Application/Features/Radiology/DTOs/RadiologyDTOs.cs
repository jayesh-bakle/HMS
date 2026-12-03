using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.Radiology.DTOs
{
    public class CreateRadiologyTestRequest
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [MaxLength(100)]
        public string SubCategory { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Unit { get; set; } = string.Empty;

        [MaxLength(50)]
        public string BodyPart { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Modality { get; set; } = string.Empty;

        public string PreparationInstructions { get; set; } = string.Empty;

        public decimal Price { get; set; } = 0;
        
        public bool IsActive { get; set; } = true;
    }

    public class UpdateRadiologyTestRequest
    {
        [Required]
        public string RadiologyTestId { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [MaxLength(100)]
        public string SubCategory { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string BodyPart { get; set; } = string.Empty;
        public string Modality { get; set; } = string.Empty;
        public string PreparationInstructions { get; set; } = string.Empty;
        public decimal? Price { get; set; }
        public bool? IsActive { get; set; }
    }

    public class CreateRadiologyOrderRequest
    {
        [Required]
        public string PatientId { get; set; } = string.Empty;

        [Required]
        public string DoctorId { get; set; } = string.Empty;

        public string AppointmentId { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string Status { get; set; } = "Ordered";

        [MaxLength(20)]
        public string Priority { get; set; } = "Normal";

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;

        [Required]
        public List<CreateRadiologyOrderItemRequest> Items { get; set; } = new();
    }

    public class CreateRadiologyOrderItemRequest
    {
        [Required]
        public string RadiologyTestId { get; set; } = string.Empty;
    }

    public class UpdateRadiologyOrderRequest
    {
        [Required]
        public string RadiologyOrderId { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string Priority { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;
    }

    public class CreateRadiologyResultRequest
    {
        [Required]
        public string RadiologyOrderItemId { get; set; } = string.Empty;

        [Required]
        public string Findings { get; set; } = string.Empty;

        public string Impression { get; set; } = string.Empty;

        public string Recommendations { get; set; } = string.Empty;

        public string ReportedBy { get; set; } = string.Empty;

        public List<string> ImageUrls { get; set; } = new();

        public string Notes { get; set; } = string.Empty;
    }

    public class UpdateRadiologyResultRequest
    {
        [Required]
        public string RadiologyResultId { get; set; } = string.Empty;

        public string Findings { get; set; } = string.Empty;

        public string Impression { get; set; } = string.Empty;

        public string Recommendations { get; set; } = string.Empty;

        public List<string> ImageUrls { get; set; } = new();

        public string Notes { get; set; } = string.Empty;
    }

    public class VerifyRadiologyResultRequest
    {
        [Required]
        public string RadiologyResultId { get; set; } = string.Empty;

        public string VerifiedBy { get; set; } = string.Empty;
    }

    public class CreateRadiologyReportRequest
    {
        [Required]
        public string RadiologyResultId { get; set; } = string.Empty;

        [Required]
        public string ReportedBy { get; set; } = string.Empty;

        [Required]
        public string Findings { get; set; } = string.Empty;

        public string Impression { get; set; } = string.Empty;

        public string Recommendations { get; set; } = string.Empty;

        public string SignedBy { get; set; } = string.Empty;

        public List<string> ImageUrls { get; set; } = new();
    }

    public class RadiologyTestResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string SubCategory { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string BodyPart { get; set; } = string.Empty;
        public string Modality { get; set; } = string.Empty;
        public string PreparationInstructions { get; set; } = string.Empty;
        public decimal Price { get; set; } = 0;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class RadiologyTestListResponse
    {
        public List<RadiologyTestResponse> RadiologyTests { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class RadiologyOrderResponse
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string PatientUHID { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string AppointmentId { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public List<RadiologyOrderItemResponse> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class RadiologyOrderItemResponse
    {
        public string Id { get; set; } = string.Empty;
        public string RadiologyOrderId { get; set; } = string.Empty;
        public string RadiologyTestId { get; set; } = string.Empty;
        public string RadiologyTestName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ResultId { get; set; } = string.Empty;
        public string Findings { get; set; } = string.Empty;
        public string Impression { get; set; } = string.Empty;
        public bool IsVerified { get; set; }
        public string VerifiedBy { get; set; } = string.Empty;
        public string VerifiedByName { get; set; } = string.Empty;
        public DateTime? VerifiedAt { get; set; }
        public List<string> ImageUrls { get; set; } = new();
        public string Notes { get; set; } = string.Empty;
    }

    public class RadiologyOrderListResponse
    {
        public List<RadiologyOrderResponse> RadiologyOrders { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class RadiologyResultResponse
    {
        public string Id { get; set; } = string.Empty;
        public string RadiologyOrderItemId { get; set; } = string.Empty;
        public string RadiologyOrderNumber { get; set; } = string.Empty;
        public string RadiologyTestId { get; set; } = string.Empty;
        public string RadiologyTestName { get; set; } = string.Empty;
        public string Findings { get; set; } = string.Empty;
        public string Impression { get; set; } = string.Empty;
        public string Recommendations { get; set; } = string.Empty;
        public string ReportedBy { get; set; } = string.Empty;
        public DateTime ReportedAt { get; set; }
        public bool IsVerified { get; set; }
        public string VerifiedBy { get; set; } = string.Empty;
        public DateTime? VerifiedAt { get; set; }
        public List<string> ImageUrls { get; set; } = new();
        public string Notes { get; set; } = string.Empty;
    }

    public class RadiologyResultListResponse
    {
        public List<RadiologyResultResponse> RadiologyResults { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class RadiologyOrderSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "OrderDate";
        public string SortOrder { get; set; } = "desc";
    }

    public class RadiologyResultSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string RadiologyTestId { get; set; } = string.Empty;
        public bool? IsVerified { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "CreatedAt";
        public string SortOrder { get; set; } = "desc";
    }
}