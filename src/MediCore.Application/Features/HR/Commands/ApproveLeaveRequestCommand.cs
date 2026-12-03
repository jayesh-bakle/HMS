using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Commands
{
    public class ApproveLeaveRequestCommand : IRequest<bool>
    {
        public string LeaveRequestId { get; set; } = string.Empty;
        public string ApprovedBy { get; set; } = string.Empty;
    }
}
