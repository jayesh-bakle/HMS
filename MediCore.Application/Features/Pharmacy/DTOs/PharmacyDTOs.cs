using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.Pharmacy.DTOs
{
    public class CreatePrescriptionRequest
    {
        [Required] public string PatientId { get; set; } = string.Empty;
        [Required] public string DoctorId { get; set; } = string.Empty;
        public string? AppointmentId { get; set; }
        public DateTime PrescriptionDate { get; set; } = DateTime.UtcNow;
        [MaxLength(500)] public string Notes { get; set; } = string.Empty;
        [MaxLength(50)] public string Status { get; set; } = "Active";
        public List<CreatePrescriptionItemRequest> Items { get; set; } = new();
    }
    public class CreatePrescriptionItemRequest
    {
        [Required] public string MedicineId { get; set; } = string.Empty;
        [MaxLength(100)] public string Dosage { get; set; } = string.Empty;
        [MaxLength(100)] public string Frequency { get; set; } = string.Empty;
        [MaxLength(100)] public string Duration { get; set; } = string.Empty;
        [MaxLength(500)] public string Instructions { get; set; } = string.Empty;
        [Range(1, int.MaxValue)] public int Quantity { get; set; } = 1;
        [Range(0, double.MaxValue)] public decimal UnitPrice { get; set; } = 0;
        [Range(0, double.MaxValue)] public decimal TotalPrice { get; set; } = 0;
    }
    public class UpdatePrescriptionRequest
    {
        [Required] public string PrescriptionId { get; set; } = string.Empty;
        [MaxLength(500)] public string Notes { get; set; } = string.Empty;
        [MaxLength(50)] public string Status { get; set; } = string.Empty;
    }
    public class PrescriptionResponse
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string? AppointmentId { get; set; }
        public DateTime PrescriptionDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public List<PrescriptionItemResponse> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }
    public class PrescriptionItemResponse
    {
        public string Id { get; set; } = string.Empty;
        public string PrescriptionId { get; set; } = string.Empty;
        public string MedicineId { get; set; } = string.Empty;
        public string MedicineName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Instructions { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }
    public class PrescriptionListResponse
    {
        public List<PrescriptionResponse> Prescriptions { get; set; } = new();
        public int TotalCount { get; set; }
    }
    public class CreateMedicineRequest
    {
        [Required][MaxLength(200)] public string Name { get; set; } = string.Empty;
        [MaxLength(200)] public string GenericName { get; set; } = string.Empty;
        [MaxLength(200)] public string BrandName { get; set; } = string.Empty;
        [MaxLength(100)] public string Category { get; set; } = string.Empty;
        [MaxLength(200)] public string Manufacturer { get; set; } = string.Empty;
        [MaxLength(50)] public string Unit { get; set; } = string.Empty;
        [MaxLength(100)] public string Strength { get; set; } = string.Empty;
        [MaxLength(20)] public string HSNCode { get; set; } = string.Empty;
        [Range(0, double.MaxValue)] public decimal? GSTRate { get; set; }
        public bool IsActive { get; set; } = true;
    }
    public class MedicineResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string GenericName { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string Strength { get; set; } = string.Empty;
        public string HSNCode { get; set; } = string.Empty;
        public decimal? GSTRate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    public class MedicineListResponse
    {
        public List<MedicineResponse> Medicines { get; set; } = new();
        public int TotalCount { get; set; }
    }
}
