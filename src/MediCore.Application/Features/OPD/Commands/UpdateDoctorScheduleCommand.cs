using MediatR;

namespace MediCore.Application.Features.OPD.Commands
{
    public class UpdateDoctorScheduleCommand : IRequest<bool>
    {
        public string ScheduleId { get; set; } = string.Empty;
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public int? SlotDuration { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
