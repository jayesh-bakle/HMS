using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.HR.DTOs
{
    public class CreateEmployeeRequest
    {
        [Required]
        [MaxLength(50)]
        public string EmployeeCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string MiddleName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string DepartmentId { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Designation { get; set; } = string.Empty;

        [Required]
        public DateTime JoiningDate { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Salary { get; set; }

        [MaxLength(100)]
        public string BankAccountNumber { get; set; } = string.Empty;

        [MaxLength(20)]
        public string BankIFSC { get; set; } = string.Empty;

        [MaxLength(20)]
        public string PAN { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Aadhaar { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        [MaxLength(500)]
        public string EmergencyContactName { get; set; } = string.Empty;

        [MaxLength(20)]
        public string EmergencyContactPhone { get; set; } = string.Empty;

        [MaxLength(50)]
        public string BloodGroup { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Nationality { get; set; } = string.Empty;
    }
}