using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Commands
{
    public class RejectLeaveRequestCommand : IRequest<bool>
    {
        public string LeaveRequestId { get; set; } = string.Empty;
        public string RejectedBy { get; set; } = string.Empty;
        public string RejectionReason { get; set; } = string.Empty;
    }
}
