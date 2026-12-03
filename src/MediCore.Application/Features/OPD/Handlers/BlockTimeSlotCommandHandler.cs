using MediatR;
using MediCore.Application.Features.OPD.Commands;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class BlockTimeSlotCommandHandler : IRequestHandler<BlockTimeSlotCommand, bool>
    {
        private readonly IDoctorScheduleService _doctorScheduleService;

        public BlockTimeSlotCommandHandler(IDoctorScheduleService doctorScheduleService)
        {
            _doctorScheduleService = doctorScheduleService;
        }

        public async Task<bool> Handle(BlockTimeSlotCommand request, CancellationToken cancellationToken)
        {
            return await _doctorScheduleService.BlockTimeSlotAsync(request.ScheduleId, request.StartTime, request.EndTime, request.Reason);
        }
    }
}
