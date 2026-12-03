using MediatR;

namespace MediCore.Application.Features.OPD.Commands
{
    public class DeleteDoctorScheduleCommand : IRequest<bool>
    {
        public string ScheduleId { get; set; } = string.Empty;
    }
}
