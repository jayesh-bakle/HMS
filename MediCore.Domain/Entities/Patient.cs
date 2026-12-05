using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Domain.Entities;

/// <summary>
/// Represents a registered patient in the hospital system.
/// </summary>
public class Patient
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Unique Hospital Unique IDentifier.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string UHID { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? MiddleName { get; set; }

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? FullName => $"{FirstName} {MiddleName} {LastName}".Trim();

    [Column(TypeName = "timestamp with time zone")]
    public DateTime DateOfBirth { get; set; }

    [MaxLength(20)]
    public string? BloodGroup { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [MaxLength(20)]
    public string? MobileNumber { get; set; }

    [MaxLength(20)]
    public string? AlternateMobile { get; set; }

    [MaxLength(500)]
    public string? EmergencyContact { get; set; }

    [MaxLength(100)]
    public string? Allergies { get; set; }

    [MaxLength(500)]
    public string? MedicalHistory { get; set; }

    [MaxLength(500)]
    public string? PreviousSurgeries { get; set; }

    [MaxLength(500)]
    public string? ExistingDiseases { get; set; }

    [MaxLength(50)]
    public string? ABHAID { get; set; } // ABDH ABHA ID where applicable

    [MaxLength(20)]
    public string? Gender { get; set; }

    [MaxLength(30)]
    public string? MaritalStatus { get; set; }

    [MaxLength(50)]
    public string? Nationality { get; set; }

    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    [MaxLength(100)]
    public string? Email { get; set; }

    [MaxLength(500)]
    public string? PhotographUrl { get; set; }

    public bool IsActive { get; set; } = true;

    [MaxLength(50)]
    public string Status { get; set; } = "Active";

    [Column(TypeName = "timestamp with time zone")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "timestamp with time zone")]
    public DateTime? UpdatedAt { get; set; }

    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    // Navigation properties
    public virtual ICollection<PatientVisit> Visits { get; set; } = new List<PatientVisit>();
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public virtual ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public virtual ICollection<Admission> Admissions { get; set; } = new List<Admission>();
}
