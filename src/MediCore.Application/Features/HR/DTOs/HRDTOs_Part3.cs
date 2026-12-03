using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.HR.DTOs
{
    public class CreatePayrollRequest
    {
        [Required]
        public string EmployeeId { get; set; } = string.Empty;

        [Required]
        public int Month { get; set; }

        [Required]
        public int Year { get; set; }

        [Range(0, double.MaxValue)]
        public decimal BasicSalary { get; set; }

        public decimal HRA { get; set; } = 0;
        public decimal DA { get; set; } = 0;
        public decimal TA { get; set; } = 0;
        public decimal MA { get; set; } = 0;
        public decimal OtherAllowances { get; set; } = 0;
        public decimal GrossSalary { get; set; }

        public decimal PF { get; set; } = 0;
        public decimal ESI { get; set; } = 0;
        public decimal PT { get; set; } = 0;
        public decimal TDS { get; set; } = 0;
        public decimal OtherDeductions { get; set; } = 0;
        public decimal TotalDeductions { get; set; }

        public decimal NetSalary { get; set; }
    }

    public class UpdatePayrollRequest
    {
        [Required]
        public string PayrollId { get; set; } = string.Empty;

        public decimal? BasicSalary { get; set; }
        public decimal? HRA { get; set; }
        public decimal? DA { get; set; }
        public decimal? TA { get; set; }
        public decimal? MA { get; set; }
        public decimal? OtherAllowances { get; set; }
        public decimal? GrossSalary { get; set; }

        public decimal? PF { get; set; }
        public decimal? ESI { get; set; }
        public decimal? PT { get; set; }
        public decimal? TDS { get; set; }
        public decimal? OtherDeductions { get; set; }
        public decimal? TotalDeductions { get; set; }

        public decimal? NetSalary { get; set; }
    }

    public class PayrollResponse
    {
        public string Id { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal HRA { get; set; }
        public decimal DA { get; set; }
        public decimal TA { get; set; }
        public decimal MA { get; set; }
        public decimal OtherAllowances { get; set; }
        public decimal GrossSalary { get; set; }
        public decimal PF { get; set; }
        public decimal ESI { get; set; }
        public decimal PT { get; set; }
        public decimal TDS { get; set; }
        public decimal OtherDeductions { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetSalary { get; set; }
        public string Status { get; set; } = string.Empty; // Draft, Processed, Paid
        public DateTime? ProcessedAt { get; set; }
        public string ProcessedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class PayrollListResponse
    {
        public List<PayrollResponse> Payrolls { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class PayrollSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public int? Month { get; set; }
        public int? Year { get; set; }
        public string Status { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "CreatedAt";
        public string SortOrder { get; set; } = "desc";
    }

    public class PayrollSummaryResponse
    {
        public decimal TotalGrossSalary { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal TotalNetSalary { get; set; }
        public int TotalEmployees { get; set; }
        public int ProcessedCount { get; set; }
        public int PendingCount { get; set; }
    }

    public class PayslipResponse
    {
        public PayrollResponse Payroll { get; set; } = new();
        public EmployeeResponse Employee { get; set; } = new();
        public List<PayslipItemResponse> Earnings { get; set; } = new();
        public List<PayslipItemResponse> Deductions { get; set; } = new();
        public string GeneratedBy { get; set; } = string.Empty;
        public DateTime GeneratedAt { get; set; }
    }

    public class PayslipItemResponse
    {
        public string Component { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public bool IsEarning { get; set; }
    }
}