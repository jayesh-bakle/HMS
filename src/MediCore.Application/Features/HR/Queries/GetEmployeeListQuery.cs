using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Queries
{
    public class GetEmployeeListQuery : IRequest<EmployeeListResponse>
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string DepartmentId { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "CreatedAt";
        public string SortOrder { get; set; } = "desc";
    }
}
