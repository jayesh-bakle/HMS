using MediatR;

namespace MediCore.Application.Features.OPD.Commands
{
    public class UnblockTimeSlotCommand : IRequest<bool>
    {
        public string ScheduleId { get; set; } = string.Empty;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}
