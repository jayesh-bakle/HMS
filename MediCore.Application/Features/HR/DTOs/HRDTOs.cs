using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.HR.DTOs
{
    public class CreateDoctorRequest
    {
        [Required][MaxLength(100)] public string FirstName { get; set; } = string.Empty;
        [Required][MaxLength(100)] public string LastName { get; set; } = string.Empty;
        [MaxLength(100)] public string Specialization { get; set; } = string.Empty;
        [MaxLength(200)] public string Qualification { get; set; } = string.Empty;
        [MaxLength(20)] public string Gender { get; set; } = string.Empty;
        [MaxLength(50)] public string ContactNumber { get; set; } = string.Empty;
        [MaxLength(100)] public string Email { get; set; } = string.Empty;
        [Required] public string HospitalId { get; set; } = string.Empty;
        public string? DepartmentId { get; set; }
        [MaxLength(50)] public string LicenseNumber { get; set; } = string.Empty;
        public int? ExperienceYears { get; set; }
        [Range(0, double.MaxValue)] public decimal? ConsultationFee { get; set; }
    }
    public class UpdateDoctorRequest
    {
        [Required] public string DoctorId { get; set; } = string.Empty;
        [MaxLength(100)] public string FirstName { get; set; } = string.Empty;
        [MaxLength(100)] public string LastName { get; set; } = string.Empty;
        [MaxLength(100)] public string Specialization { get; set; } = string.Empty;
        [MaxLength(200)] public string Qualification { get; set; } = string.Empty;
        [MaxLength(20)] public string Gender { get; set; } = string.Empty;
        [MaxLength(50)] public string ContactNumber { get; set; } = string.Empty;
        [MaxLength(100)] public string Email { get; set; } = string.Empty;
        public string? DepartmentId { get; set; }
        [MaxLength(50)] public string LicenseNumber { get; set; } = string.Empty;
        public int? ExperienceYears { get; set; }
        [Range(0, double.MaxValue)] public decimal? ConsultationFee { get; set; }
        [MaxLength(50)] public string Status { get; set; } = string.Empty;
    }
    public class DoctorResponse
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}".Trim();
        public string Specialization { get; set; } = string.Empty;
        public string Qualification { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string HospitalId { get; set; } = string.Empty;
        public string HospitalName { get; set; } = string.Empty;
        public string? DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public int? ExperienceYears { get; set; }
        public decimal? ConsultationFee { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
    public class DoctorListResponse
    {
        public List<DoctorResponse> Doctors { get; set; } = new();
        public int TotalCount { get; set; }
    }
    public class CreateEmployeeRequest
    {
        [Required][MaxLength(50)] public string EmployeeCode { get; set; } = string.Empty;
        [Required][MaxLength(100)] public string FirstName { get; set; } = string.Empty;
        [Required][MaxLength(100)] public string LastName { get; set; } = string.Empty;
        [MaxLength(100)] public string Email { get; set; } = string.Empty;
        [MaxLength(20)] public string Phone { get; set; } = string.Empty;
        public string? DepartmentId { get; set; }
        [MaxLength(100)] public string Designation { get; set; } = string.Empty;
        public DateTime? JoiningDate { get; set; }
        [Range(0, double.MaxValue)] public decimal? Salary { get; set; }
    }

    public class UpdateEmployeeRequest
    {
        [Required] public string EmployeeId { get; set; } = string.Empty;
        [MaxLength(50)] public string EmployeeCode { get; set; } = string.Empty;
        [MaxLength(100)] public string FirstName { get; set; } = string.Empty;
        [MaxLength(100)] public string LastName { get; set; } = string.Empty;
        [MaxLength(100)] public string Email { get; set; } = string.Empty;
        [MaxLength(20)] public string Phone { get; set; } = string.Empty;
        public string? DepartmentId { get; set; }
        [MaxLength(100)] public string Designation { get; set; } = string.Empty;
        public DateTime? JoiningDate { get; set; }
        [Range(0, double.MaxValue)] public decimal? Salary { get; set; }
        [MaxLength(50)] public string Status { get; set; } = string.Empty;
    }
    public class EmployeeResponse
    {
        public string Id { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}".Trim();
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public DateTime? JoiningDate { get; set; }
        public decimal? Salary { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
    public class EmployeeListResponse
    {
        public List<EmployeeResponse> Employees { get; set; } = new();
        public int TotalCount { get; set; }
    }
}
