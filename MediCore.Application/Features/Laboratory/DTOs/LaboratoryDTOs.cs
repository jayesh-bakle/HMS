using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.Laboratory.DTOs
{
    public class CreateLabOrderRequest
    {
        [Required] public string PatientId { get; set; } = string.Empty;
        [Required] public string DoctorId { get; set; } = string.Empty;
        public string? AppointmentId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        [MaxLength(50)] public string Priority { get; set; } = "Normal";
        [MaxLength(500)] public string Notes { get; set; } = string.Empty;
        public List<CreateLabOrderItemRequest> Items { get; set; } = new();
    }
    public class CreateLabOrderItemRequest
    {
        [Required] public string LabTestId { get; set; } = string.Empty;
        [MaxLength(500)] public string Instructions { get; set; } = string.Empty;
    }
    public class LabOrderResponse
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
        public List<LabOrderItemResponse> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }
    public class LabOrderItemResponse
    {
        public string Id { get; set; } = string.Empty;
        public string LabOrderId { get; set; } = string.Empty;
        public string LabTestId { get; set; } = string.Empty;
        public string LabTestName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? ResultValue { get; set; }
        public string? ResultText { get; set; }
        public bool IsAbnormal { get; set; }
    }
    public class LabOrderListResponse
    {
        public List<LabOrderResponse> LabOrders { get; set; } = new();
        public int TotalCount { get; set; }
    }
}
