using MediatR;
using MediCore.Application.Features.OPD.Queries;
using MediCore.Application.Features.OPD.DTOs;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class GetAppointmentsByPatientQueryHandler : IRequestHandler<GetAppointmentsByPatientQuery, AppointmentListResponse>
    {
        private readonly IAppointmentService _appointmentService;

        public GetAppointmentsByPatientQueryHandler(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        public async Task<AppointmentListResponse> Handle(GetAppointmentsByPatientQuery request, CancellationToken cancellationToken)
        {
            return await _appointmentService.GetAppointmentsByPatientAsync(request.PatientId, request.DateFrom, request.DateTo, request.Status);
        }
    }
}
