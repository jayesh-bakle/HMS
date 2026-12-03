using MediatR;
using MediCore.Application.Features.HR.Commands;
using MediCore.Application.Features.HR.DTOs;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class CreateLeaveRequestCommandHandler : IRequestHandler<CreateLeaveRequestCommand, string>
    {
        private readonly ILeaveService _leaveService;

        public CreateLeaveRequestCommandHandler(ILeaveService leaveService)
        {
            _leaveService = leaveService;
        }

        public async Task<string> Handle(CreateLeaveRequestCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreateLeaveRequestRequest
            {
                EmployeeId = request.EmployeeId,
                LeaveTypeId = request.LeaveTypeId,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Reason = request.Reason,
                IsHalfDay = request.IsHalfDay
            };

            return await _leaveService.CreateLeaveRequestAsync(requestDto);
        }
    }
}
