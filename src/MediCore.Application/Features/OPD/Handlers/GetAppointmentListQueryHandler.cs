using MediatR;
using MediCore.Application.Features.OPD.Queries;
using MediCore.Application.Features.OPD.DTOs;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class GetAppointmentListQueryHandler : IRequestHandler<GetAppointmentListQuery, AppointmentListResponse>
    {
        private readonly IAppointmentService _appointmentService;

        public GetAppointmentListQueryHandler(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        public async Task<AppointmentListResponse> Handle(GetAppointmentListQuery request, CancellationToken cancellationToken)
        {
            return await _appointmentService.GetAppointmentListAsync(request);
        }
    }
}
