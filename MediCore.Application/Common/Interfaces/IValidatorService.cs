using FluentValidation;
using FluentValidation.Results;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Common.Interfaces;

/// <summary>
/// Service for validating requests using FluentValidation.
/// </summary>
public interface IValidatorService
{
    Task<ValidationResult> ValidateAsync<T>(T request, CancellationToken cancellationToken = default);
}
