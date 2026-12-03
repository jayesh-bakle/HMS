using MediatR;
using MediCore.Application.Features.OPD.DTOs;

namespace MediCore.Application.Features.OPD.Commands
{
    public class CancelAppointmentCommand : IRequest<bool>
    {
        public string AppointmentId { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }
}
