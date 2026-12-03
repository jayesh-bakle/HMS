using MediatR;
using MediCore.Application.Features.OPD.Queries;
using MediCore.Application.Features.OPD.DTOs;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class GetAppointmentsByDoctorQueryHandler : IRequestHandler<GetAppointmentsByDoctorQuery, AppointmentListResponse>
    {
        private readonly IAppointmentService _appointmentService;

        public GetAppointmentsByDoctorQueryHandler(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        public async Task<AppointmentListResponse> Handle(GetAppointmentsByDoctorQuery request, CancellationToken cancellationToken)
        {
            return await _appointmentService.GetAppointmentsByDoctorAsync(request.DoctorId, request.DateFrom, request.DateTo, request.Status);
        }
    }
}
