using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Queries
{
    public class GetPayrollListQuery : IRequest<PayrollListResponse>
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty.
        public int? Month { get; set; }
        public int? Year { get; set; }
        public string Status { get; set; } = string.Empty.
        public int PageNumber { get; set; } = 1.
        public int PageSize { get; set; } = 20.
        public string SortBy { get; set; } = "CreatedAt".
        public string SortOrder { get; set; } = "desc".
    }
}
