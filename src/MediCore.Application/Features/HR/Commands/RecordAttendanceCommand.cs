using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Commands
{
    public class RecordAttendanceCommand : IRequest<string>
    {
        public string EmployeeId { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TimeSpan? CheckInTime { get; set; }
        public TimeSpan? CheckOutTime { get; set; }
        public string Status { get; set; } = string.Empty; // Present, Absent, Late, HalfDay, OnLeave
        public string Shift { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
    }
}
