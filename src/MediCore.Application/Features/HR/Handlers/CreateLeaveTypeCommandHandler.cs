using MediatR;
using MediCore.Application.Features.HR.Commands;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class CreateLeaveTypeCommandHandler : IRequestHandler<CreateLeaveTypeCommand, string>
    {
        private readonly ILeaveService _leaveService;

        public CreateLeaveTypeCommandHandler(ILeaveService leaveService)
        {
            _leaveService = leaveService;
        }

        public async Task<string> Handle(CreateLeaveTypeCommand request, CancellationToken cancellationToken)
        {
            return await _leaveService.CreateLeaveTypeAsync(request.Name, request.Description, request.MaxDaysPerYear, request.IsCarryForward, request.RequiresApproval);
        }
    }
}
