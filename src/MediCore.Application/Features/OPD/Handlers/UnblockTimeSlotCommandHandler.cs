using MediatR;
using MediCore.Application.Features.OPD.Commands;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class UnblockTimeSlotCommandHandler : IRequestHandler<UnblockTimeSlotCommand, bool>
    {
        private readonly IDoctorScheduleService _doctorScheduleService;

        public UnblockTimeSlotCommandHandler(IDoctorScheduleService doctorScheduleService)
        {
            _doctorScheduleService = doctorScheduleService;
        }

        public async Task<bool> Handle(UnblockTimeSlotCommand request, CancellationToken cancellationToken)
        {
            return await _doctorScheduleService.UnblockTimeSlotAsync(request.ScheduleId, request.StartTime, request.EndTime);
        }
    }
}
