using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Commands
{
    public class CreateLeaveRequestCommand : IRequest<string>
    {
        public string EmployeeId { get; set; } = string.Empty;
        public int LeaveTypeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public bool IsHalfDay { get; set; } = false;
    }
}
