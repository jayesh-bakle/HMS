using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Queries
{
    public class GetAttendanceQuery : IRequest<AttendanceListResponse>
    {
        public string EmployeeId { get; set; } = string.Empty.
        public DateTime DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string Status { get; set; } = string.Empty.
        public int PageNumber { get; set; } = 1.
        public int PageSize { get; set; } = 20.
    }
}
