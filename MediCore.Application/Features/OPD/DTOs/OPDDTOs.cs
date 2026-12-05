using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.OPD.DTOs
{
    public class CreateAppointmentRequest
    {
        [Required] public string PatientId { get; set; } = string.Empty;
        [Required] public string DoctorId { get; set; } = string.Empty;
        [Required] public string DepartmentId { get; set; } = string.Empty;
        [Required] public DateTime AppointmentDate { get; set; }
        [MaxLength(50)] public string Priority { get; set; } = "Normal";
    }
    public class UpdateAppointmentRequest
    {
        [Required] public string AppointmentId { get; set; } = string.Empty;
        [MaxLength(50)] public string Status { get; set; } = string.Empty;
        [MaxLength(50)] public string Priority { get; set; } = string.Empty;
    }
    public class AppointmentResponse
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string DepartmentId { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
    public class AppointmentListResponse
    {
        public List<AppointmentResponse> Appointments { get; set; } = new();
        public int TotalCount { get; set; }
    }
    public class AppointmentSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DepartmentId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
