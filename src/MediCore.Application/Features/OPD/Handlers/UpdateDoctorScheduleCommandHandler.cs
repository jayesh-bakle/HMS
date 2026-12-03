using MediatR;
using MediCore.Application.Features.OPD.Commands;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class UpdateDoctorScheduleCommandHandler : IRequestHandler<UpdateDoctorScheduleCommand, bool>
    {
        private readonly IDoctorScheduleService _doctorScheduleService;

        public UpdateDoctorScheduleCommandHandler(IDoctorScheduleService doctorScheduleService)
        {
            _doctorScheduleService = doctorScheduleService;
        }

        public async Task<bool> Handle(UpdateDoctorScheduleCommand request, CancellationToken cancellationToken)
        {
            return await _doctorScheduleService.UpdateScheduleAsync(request.ScheduleId, request.StartTime, request.EndTime, request.SlotDuration, request.IsActive);
        }
    }
}
