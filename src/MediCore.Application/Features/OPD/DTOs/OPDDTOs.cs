using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.OPD.DTOs
{
    public class CreateAppointmentRequest
    {
        [Required]
        public string PatientId { get; set; } = string.Empty;

        [Required]
        public string DoctorId { get; set; } = string.Empty;

        [Required]
        public string DepartmentId { get; set; } = string.Empty;

        [Required]
        public DateTime AppointmentDate { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Scheduled";

        [MaxLength(20)]
        public string Priority { get; set; } = "Normal";

        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;
    }

    public class UpdateAppointmentRequest
    {
        [Required]
        public string AppointmentId { get; set; } = string.Empty;

        public string PatientId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DepartmentId { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Priority { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;
    }

    public class CancelAppointmentRequest
    {
        [Required]
        public string AppointmentId { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;
    }

    public class RescheduleAppointmentRequest
    {
        [Required]
        public string AppointmentId { get; set; } = string.Empty;

        [Required]
        public DateTime NewAppointmentDate { get; set; }

        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;
    }

    public class GenerateTokenRequest
    {
        [Required]
        public string AppointmentId { get; set; } = string.Empty;
    }

    public class TokenResponse
    {
        public string TokenId { get; set; } = string.Empty;
        public int TokenNumber { get; set; }
        public DateTime TokenDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class AppointmentResponse
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string PatientUHID { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string DepartmentId { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string TokenId { get; set; } = string.Empty;
        public int TokenNumber { get; set; }
        public DateTime TokenDate { get; set; }
        public string TokenStatus { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class AppointmentListResponse
    {
        public List<AppointmentResponse> Appointments { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class AppointmentSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DepartmentId { get; set; } = string.Empty;
        public DateTime AppointmentDateFrom { get; set; }
        public DateTime AppointmentDateTo { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "AppointmentDate";
        public string SortOrder { get; set; } = "asc";
    }

    public class DoctorScheduleResponse
    {
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int SlotDuration { get; set; } = 15;
        public int TotalSlots { get; set; }
        public int BookedSlots { get; set; }
        public int AvailableSlots { get; set; }
        public List<TimeSlotResponse> TimeSlots { get; set; } = new();
    }

    public class TimeSlotResponse
    {
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Status { get; set; } = string.Empty; // Available, Booked, Blocked
        public string AppointmentId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
    }

    public class QueueTokenResponse
    {
        public string TokenId { get; set; } = string.Empty;
        public int TokenNumber { get; set; }
        public DateTime TokenDate { get; set; }
        public string Status { get; set; } = string.Empty; // Waiting, Called, Completed, Cancelled
        public string AppointmentId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class QueueTokenListResponse
    {
        public List<QueueTokenResponse> Tokens { get; set; } = new();
        public int TotalCount { get; set; }
        public int WaitingCount { get; set; }
        public int CompletedCount { get; set; }
        public int CancelledCount { get; set; }
    }
}
