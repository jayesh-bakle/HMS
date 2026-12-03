using MediatR;
using MediCore.Application.Features.HR.Queries;
using MediCore.Application.Features.HR.DTOs;
using MediCore.Application.Features.HR.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class GetLeaveTypesQueryHandler : IRequestHandler<GetLeaveTypesQuery, List<LeaveTypeResponse>>
    {
        private readonly ILeaveService _leaveService;

        public GetLeaveTypesQueryHandler(ILeaveService leaveService)
        {
            _leaveService = leaveService;
        }

        public async Task<List<LeaveTypeResponse>> Handle(GetLeaveTypesQuery request, CancellationToken cancellationToken)
        {
            return await _leaveService.GetLeaveTypesAsync(request.IsActive);
        }
    }
}
