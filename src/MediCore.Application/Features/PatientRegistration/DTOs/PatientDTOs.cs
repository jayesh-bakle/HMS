using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.PatientRegistration.DTOs
{
    public class CreatePatientRequest
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string MiddleName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [MaxLength(20)]
        public string Gender { get; set; } = string.Empty;

        [MaxLength(10)]
        public string BloodGroup { get; set; } = string.Empty;

        [MaxLength(30)]
        public string MaritalStatus { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Nationality { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(100)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [MaxLength(100)]
        public string EmergencyContactName { get; set; } = string.Empty;

        [MaxLength(20)]
        public string EmergencyContactPhone { get; set; } = string.Empty;

        [MaxLength(50)]
        public string EmergencyContactRelation { get; set; } = string.Empty;

        public string Allergies { get; set; } = string.Empty;
        public string MedicalHistory { get; set; } = string.Empty;
        public string ExistingDiseases { get; set; } = string.Empty;
        public string PreviousSurgeries { get; set; } = string.Empty;
        public string AbhaId { get; set; } = string.Empty;
        public string ProfilePictureUrl { get; set; } = string.Empty;
    }

    public class UpdatePatientRequest
    {
        public string PatientId { get; set; } = string.Empty;

        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string MiddleName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        [MaxLength(20)]
        public string Gender { get; set; } = string.Empty;

        [MaxLength(10)]
        public string BloodGroup { get; set; } = string.Empty;

        [MaxLength(30)]
        public string MaritalStatus { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Nationality { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(100)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [MaxLength(100)]
        public string EmergencyContactName { get; set; } = string.Empty;

        [MaxLength(20)]
        public string EmergencyContactPhone { get; set; } = string.Empty;

        [MaxLength(50)]
        public string EmergencyContactRelation { get; set; } = string.Empty;

        public string Allergies { get; set; } = string.Empty;
        public string MedicalHistory { get; set; } = string.Empty;
        public string ExistingDiseases { get; set; } = string.Empty;
        public string PreviousSurgeries { get; set; } = string.Empty;
        public string AbhaId { get; set; } = string.Empty;
        public string ProfilePictureUrl { get; set; } = string.Empty;
    }

    public class PatientResponse
    {
        public string Id { get; set; } = string.Empty;
        public string UHID { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string BloodGroup { get; set; } = string.Empty;
        public string MaritalStatus { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string EmergencyContactName { get; set; } = string.Empty;
        public string EmergencyContactPhone { get; set; } = string.Empty;
        public string EmergencyContactRelation { get; set; } = string.Empty;
        public string BloodGroup { get; set; } = string.Empty;
        public string Allergies { get; set; } = string.Empty;
        public string MedicalHistory { get; set; } = string.Empty;
        public string ExistingDiseases { get; set; } = string.Empty;
        public string PreviousSurgeries { get; set; } = string.Empty;
        public string AbhaId { get; set; } = string.Empty;
        public string ProfilePictureUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class PatientListResponse
    {
        public List<PatientResponse> Patients { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class PatientSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string UHID { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string BloodGroup { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "CreatedAt";
        public string SortOrder { get; set; } = "desc";
    }

    public class PatientVisitSummary
    {
        public string VisitId { get; set; } = string.Empty;
        public DateTime VisitDate { get; set; }
        public string VisitType { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Doctor { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class PatientDetailResponse
    {
        public PatientResponse Patient { get; set; } = new();
        public List<PatientVisitSummary> RecentVisits { get; set; } = new();
        public List<string> Allergies { get; set; } = new();
        public List<string> Medications { get; set; } = new();
        public List<string> Conditions { get; set; } = new();
    }
}
