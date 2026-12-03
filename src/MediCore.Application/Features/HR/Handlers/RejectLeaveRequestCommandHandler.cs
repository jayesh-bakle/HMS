using MediatR;
using MediCore.Application.Features.HR.Commands;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class RejectLeaveRequestCommandHandler : IRequestHandler<RejectLeaveRequestCommand, bool>
    {
        private readonly ILeaveService _leaveService;

        public RejectLeaveRequestCommandHandler(ILeaveService leaveService)
        {
            _leaveService = leaveService;
        }

        public async Task<bool> Handle(RejectLeaveRequestCommand request, CancellationToken cancellationToken)
        {
            return await _leaveService.RejectLeaveRequestAsync(request.LeaveRequestId, request.RejectedBy, request.RejectionReason);
        }
    }
}
