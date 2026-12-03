using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Patients.Queries;

/// <summary>
/// Query to get patient by UHID.
/// </summary>
public class GetPatientByUHIDQuery : IRequest<object>
{
    [Required]
    [MaxLength(20)]
    public string UHID { get; set; } = string.Empty;
}
