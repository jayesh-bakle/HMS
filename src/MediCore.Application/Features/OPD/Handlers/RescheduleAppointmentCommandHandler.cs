using MediatR;
using MediCore.Application.Features.OPD.Commands;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class RescheduleAppointmentCommandHandler : IRequestHandler<RescheduleAppointmentCommand, bool>
    {
        private readonly IAppointmentService _appointmentService;

        public RescheduleAppointmentCommandHandler(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        public async Task<bool> Handle(RescheduleAppointmentCommand request, CancellationToken cancellationToken)
        {
            return await _appointmentService.RescheduleAppointmentAsync(request.AppointmentId, request.NewAppointmentDate, request.Reason);
        }
    }
}
