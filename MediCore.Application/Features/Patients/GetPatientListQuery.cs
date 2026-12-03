using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Patients.Queries;

/// <summary>
/// Query to get patient list with pagination and filters.
/// </summary>
public class GetPatientListQuery : IRequest<object>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? SearchTerm { get; set; }
    public string? MobileNumber { get; set; }
    public string? UHID { get; set; }
    public int? HospitalId { get; set; }
    public bool? IsActive { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
