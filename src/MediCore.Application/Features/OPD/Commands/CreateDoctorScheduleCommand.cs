using MediatR;

namespace MediCore.Application.Features.OPD.Commands
{
    public class CreateDoctorScheduleCommand : IRequest<bool>
    {
        public string DoctorId { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int SlotDuration { get; set; } = 15;
    }
}
