using MediatR;
using MediCore.Application.Features.HR.Queries;
using MediCore.Application.Features.HR.DTOs;
using MediCore.Application.Features.HR.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class GetLeaveRequestsQueryHandler : IRequestHandler<GetLeaveRequestsQuery, List<LeaveResponse>>
    {
        private readonly ILeaveService _leaveService;

        public GetLeaveRequestsQueryHandler(ILeaveService leaveService)
        {
            _leaveService = leaveService;
        }

        public async Task<List<LeaveResponse>> Handle(GetLeaveRequestsQuery request, CancellationToken cancellationToken)
        {
            return await _leaveService.GetLeaveRequestsAsync(request.EmployeeId, request.LeaveTypeId, request.Status, request.DateFrom, request.DateTo, request.PageNumber, request.PageSize);
        }
    }
}
