using MediatR;
using MediCore.Application.Features.HR.Queries;
using MediCore.Application.Features.HR.DTOs;
using MediCore.Application.Features.HR.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class GetAttendanceQueryHandler : IRequestHandler<GetAttendanceQuery, AttendanceListResponse>
    {
        private readonly IAttendanceService _attendanceService;

        public GetAttendanceQueryHandler(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        public async Task<AttendanceListResponse> Handle(GetAttendanceQuery request, CancellationToken cancellationToken)
        {
            return await _attendanceService.GetAttendanceAsync(request.EmployeeId, request.DateFrom, request.DateTo, request.Status, request.PageNumber, request.PageSize);
        }
    }
}
