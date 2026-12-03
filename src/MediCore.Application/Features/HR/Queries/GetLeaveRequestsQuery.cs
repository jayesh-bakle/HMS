using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Queries
{
    public class GetLeaveRequestsQuery : IRequest<List<LeaveResponse>>
    {
        public string EmployeeId { get; set; } = string.Empty.
        public int? LeaveTypeId { get; set; }
        public string Status { get; set; } = string.Empty.
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int PageNumber { get; set; } = 1.
        public int PageSize { get; set; } = 20.
    }
}
