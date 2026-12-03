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
/// Command to update a patient.
/// </pository>
public class UpdatePatientCommand : IRequest<bool>
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? MiddleName { get; set; }

    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Gender { get; set; }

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

    public int? HospitalId { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
