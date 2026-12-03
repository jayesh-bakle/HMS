using MediatR;
using MediCore.Application.Features.HR.Commands;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class ApproveLeaveRequestCommandHandler : IRequestHandler<ApproveLeaveRequestCommand, bool>
    {
        private readonly ILeaveService _leaveService;

        public ApproveLeaveRequestCommandHandler(ILeaveService leaveService)
        {
            _leaveService = leaveService;
        }

        public async Task<bool> Handle(ApproveLeaveRequestCommand request, CancellationToken cancellationToken)
        {
            return await _leaveService.ApproveLeaveRequestAsync(request.LeaveRequestId, request.ApprovedBy);
        }
    }
}
