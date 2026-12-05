using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.IPD.DTOs
{
    public class CreateAdmissionRequest
    {
        [Required] public string PatientId { get; set; } = string.Empty;
        [Required] public string WardId { get; set; } = string.Empty;
        [Required] public string DoctorId { get; set; } = string.Empty;
        public DateTime AdmissionDate { get; set; } = DateTime.UtcNow;
        [MaxLength(50)] public string AdmissionType { get; set; } = "Emergency";
    }
    public class UpdateAdmissionRequest
    {
        [Required] public string AdmissionId { get; set; } = string.Empty;
        public DateTime? DischargeDate { get; set; }
        [MaxLength(50)] public string Status { get; set; } = string.Empty;
    }
    public class AdmissionResponse
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string WardId { get; set; } = string.Empty;
        public string WardName { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime AdmissionDate { get; set; }
        public DateTime? DischargeDate { get; set; }
        public string AdmissionType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
    public class AdmissionListResponse
    {
        public List<AdmissionResponse> Admissions { get; set; } = new();
        public int TotalCount { get; set; }
    }
}
