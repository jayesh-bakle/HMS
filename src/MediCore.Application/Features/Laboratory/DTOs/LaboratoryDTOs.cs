using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.Laboratory.DTOs
{
    public class CreateLabTestRequest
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

        public decimal? ReferenceRangeMin { get; set; }
        public decimal? ReferenceRangeMax { get; set; }
        public string ReferenceUnit { get; set; } = string.Empty;
        public string NormalRangeText { get; set; } = string.Empty;
        public decimal Price { get; set; } = 0;
        public bool IsActive { get; set; } = true;
    }

    public class UpdateLabTestRequest
    {
        [Required]
        public string LabTestId { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [MaxLength(100)]
        public string SubCategory { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal? ReferenceRangeMin { get; set; }
        public decimal? ReferenceRangeMax { get; set; }
        public string ReferenceUnit { get; set; } = string.Empty;
        public string NormalRangeText { get; set; } = string.Empty;
        public decimal? Price { get; set; }
        public bool? IsActive { get; set; }
    }

    public class CreateLabOrderRequest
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

        public List<CreateLabOrderItemRequest> Items { get; set; } = new();
    }

    public class CreateLabOrderItemRequest
    {
        [Required]
        public string LabTestId { get; set; } = string.Empty;
    }

    public class UpdateLabOrderRequest
    {
        [Required]
        public string LabOrderId { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }

    public class CreateLabSampleRequest
    {
        [Required]
        public string LabOrderId { get; set; } = string.Empty;

        [Required]
        public string LabTestId { get; set; } = string.Empty;

        public string SampleType { get; set; } = string.Empty;
        public string ContainerType { get; set; } = string.Empty;
        public string CollectedBy { get; set; } = string.Empty;
        public DateTime? CollectedAt { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class UpdateLabSampleRequest
    {
        [Required]
        public string LabSampleId { get; set; } = string.Empty;

        public string SampleType { get; set; } = string.Empty;
        public string ContainerType { get; set; } = string.Empty;
        public string CollectedBy { get; set; } = string.Empty;
        public DateTime? CollectedAt { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class CreateLabResultRequest
    {
        [Required]
        public string LabOrderItemId { get; set; } = string.Empty;

        [Required]
        public string LabSampleId { get; set; } = string.Empty;

        public string ResultValue { get; set; } = string.Empty;
        public string ResultText { get; set; } = string.Empty;
        public bool IsAbnormal { get; set; } = false;

        public string VerifiedBy { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }

    public class UpdateLabResultRequest
    {
        [Required]
        public string LabResultId { get; set; } = string.Empty;

        public string ResultValue { get; set; } = string.Empty;
        public string ResultText { get; set; } = string.Empty;
        public bool IsAbnormal { get; set; } = false;
        public bool IsVerified { get; set; } = false;
        public string VerifiedBy { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }

    public class VerifyLabResultRequest
    {
        [Required]
        public string LabResultId { get; set; } = string.Empty;
        public string VerifiedBy { get; set; } = string.Empty;
    }

    public class LabTestResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string SubCategory { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal? ReferenceRangeMin { get; set; }
        public decimal? ReferenceRangeMax { get; set; }
        public string ReferenceUnit { get; set; } = string.Empty;
        public string NormalRangeText { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class LabTestListResponse
    {
        public List<LabTestResponse> LabTests { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class LabOrderResponse
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string AppointmentId { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public List<LabOrderItemResponse> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class LabOrderItemResponse
    {
        public string Id { get; set; } = string.Empty;
        public string LabOrderId { get; set; } = string.Empty;
        public string LabTestId { get; set; } = string.Empty;
        public string LabTestName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string LabSampleId { get; set; } = string.Empty;
        public string ResultValue { get; set; } = string.Empty;
        public string ResultText { get; set; } = string.Empty;
        public bool IsAbnormal { get; set; }
        public bool IsVerified { get; set; }
        public string VerifiedBy { get; set; } = string.Empty;
        public string VerifiedByName { get; set; } = string.Empty;
        public DateTime? VerifiedAt { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class LabOrderListResponse
    {
        public List<LabOrderResponse> LabOrders { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class LabSampleResponse
    {
        public string Id { get; set; } = string.Empty;
        public string LabOrderId { get; set; } = string.Empty;
        public string LabOrderNumber { get; set; } = string.Empty;
        public string LabTestId { get; set; } = string.Empty;
        public string LabTestName { get; set; } = string.Empty;
        public string SampleType { get; set; } = string.Empty;
        public string ContainerType { get; set; } = string.Empty;
        public string CollectedBy { get; set; } = string.Empty;
        public DateTime? CollectedAt { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class LabResultResponse
    {
        public string Id { get; set; } = string.Empty;
        public string LabOrderItemId { get; set; } = string.Empty;
        public string LabOrderNumber { get; set; } = string.Empty;
        public string LabTestId { get; set; } = string.Empty;
        public string LabTestName { get; set; } = string.Empty;
        public string LabSampleId { get; set; } = string.Empty;
        public string ResultValue { get; set; } = string.Empty;
        public string ResultText { get; set; } = string.Empty;
        public bool IsAbnormal { get; set; }
        public bool IsVerified { get; set; }
        public string VerifiedBy { get; set; } = string.Empty;
        public DateTime? VerifiedAt { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class LabResultListResponse
    {
        public List<LabResultResponse> LabResults { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class LabOrderSearchRequest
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

    public class LabResultSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string LabTestId { get; set; } = string.Empty;
        public bool? IsAbnormal { get; set; }
        public bool? IsVerified { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "CreatedAt";
        public string SortOrder { get; set; } = "desc";
    }
}