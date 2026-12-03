using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Commands
{
    public class UpdateAttendanceCommand : IRequest<bool>
    {
        public string AttendanceId { get; set; } = string.Empty;
        public TimeSpan? CheckInTime { get; set; }
        public TimeSpan? CheckOutTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Shift { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
    }
}
