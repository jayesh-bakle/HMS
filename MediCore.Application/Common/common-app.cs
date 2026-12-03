using System;
using System.Collections.Generic;

namespace MediCore.Application.Common;

/// <summary>
/// Base response model.
/// </summary>
public class BaseResponse
{
    public bool Success { get; set; } = true;
    public string? Message { get; set; }
    public List<string>? Errors { get; set; } = new();
}

/// <summary>
/// Base request model.
/// </summary>
public class BaseRequest
{
    public bool IsValid { get; set; } = true;
}
