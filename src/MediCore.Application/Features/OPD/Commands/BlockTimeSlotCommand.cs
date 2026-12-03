using MediatR;

namespace MediCore.Application.Features.OPD.Commands
{
    public class BlockTimeSlotCommand : IRequest<bool>
    {
        public string ScheduleId { get; set; } = string.Empty;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
