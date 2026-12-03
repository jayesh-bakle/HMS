using MediatR;
using MediCore.Application.Features.OPD.DTOs;

namespace MediCore.Application.Features.OPD.Queries
{
    public class GetAppointmentByIdQuery : IRequest<AppointmentResponse>
    {
        public string AppointmentId { get; set; } = string.Empty;
    }
}
