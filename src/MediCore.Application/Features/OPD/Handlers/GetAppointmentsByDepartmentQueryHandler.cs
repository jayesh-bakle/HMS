using MediatR;
using MediCore.Application.Features.OPD.Queries;
using MediCore.Application.Features.OPD.DTOs;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class GetAppointmentsByDepartmentQueryHandler : IRequestHandler<GetAppointmentsByDepartmentQuery, AppointmentListResponse>
    {
        private readonly IAppointmentService _appointmentService;

        public GetAppointmentsByDepartmentQueryHandler(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        public async Task<AppointmentListResponse> Handle(GetAppointmentsByDepartmentQuery request, CancellationToken cancellationToken)
        {
            return await _appointmentService.GetAppointmentsByDepartmentAsync(request.DepartmentId, request.DateFrom, request.DateTo, request.Status);
        }
    }
}
