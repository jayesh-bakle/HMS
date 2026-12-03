using MediatR;
using MediCore.Application.Features.OPD.DTOs;

namespace MediCore.Application.Features.OPD.Commands
{
    public class RescheduleAppointmentCommand : IRequest<bool>
    {
        public string AppointmentId { get; set; } = string.Empty;
        public DateTime NewAppointmentDate { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
