using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.Radiology.DTOs
{
    public class CreateRadiologyOrderRequest
    {
        [Required] public string PatientId { get; set; } = string.Empty;
        [Required] public string DoctorId { get; set; } = string.Empty;
        public string? AppointmentId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        [MaxLength(50)] public string Priority { get; set; } = "Normal";
        [MaxLength(500)] public string Notes { get; set; } = string.Empty;
        public List<CreateRadiologyOrderItemRequest> Items { get; set; } = new();
    }
    public class CreateRadiologyOrderItemRequest
    {
        [Required] public string RadiologyTestId { get; set; } = string.Empty;
        [MaxLength(500)] public string Instructions { get; set; } = string.Empty;
    }
    public class RadiologyOrderResponse
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string? AppointmentId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public List<RadiologyOrderItemResponse> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }
    public class RadiologyOrderItemResponse
    {
        public string Id { get; set; } = string.Empty;
        public string RadiologyOrderId { get; set; } = string.Empty;
        public string RadiologyTestId { get; set; } = string.Empty;
        public string RadiologyTestName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? ResultValue { get; set; }
        public string? ResultText { get; set; }
        public bool IsAbnormal { get; set; }
    }
    public class RadiologyOrderListResponse
    {
        public List<RadiologyOrderResponse> RadiologyOrders { get; set; } = new();
        public int TotalCount { get; set; }
    }
}
