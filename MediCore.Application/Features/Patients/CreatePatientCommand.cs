using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using FluentValidation;
using System;
using System.ComponentModel.DataAnnotations;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Patients.Commands;

/// <summary>
/// Command to create a new patient.
/// </summary>
public class CreatePatientCommand : IRequest<object>
{
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? MiddleName { get; set; }

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Gender { get; set; }

    [MaxLength(20)]
    public string? BloodGroup { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [MaxLength(20)]
    public string? MobileNumber { get; set; }

    [MaxLength(500)]
    public string? EmergencyContact { get; set; }

    [MaxLength(500)]
    public string? MedicalHistory { get; set; }

    [MaxLength(500)]
    public string? ExistingDiseases { get; set; }

    [MaxLength(500)]
    public string? PreviousSurgeries { get; set; }

    [MaxLength(50)]
    public string? ABHAID { get; set; }

    [MaxLength(20)]
    public string? Status { get; set; } = "Active";

    public int? HospitalId { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
