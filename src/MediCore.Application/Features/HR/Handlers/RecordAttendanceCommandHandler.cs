using MediatR;
using MediCore.Application.Features.HR.Commands;
using MediCore.Application.Features.HR.DTOs;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class RecordAttendanceCommandHandler : IRequestHandler<RecordAttendanceCommand, string>
    {
        private readonly IAttendanceService _attendanceService;

        public RecordAttendanceCommandHandler(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        public async Task<string> Handle(RecordAttendanceCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new RecordAttendanceRequest
            {
                EmployeeId = request.EmployeeId,
                Date = request.Date,
                CheckInTime = request.CheckInTime,
                CheckOutTime = request.CheckOutTime,
                Status = request.Status,
                Shift = request.Shift,
                Remarks = request.Remarks
            };

            return await _attendanceService.RecordAttendanceAsync(requestDto);
        }
    }
}
