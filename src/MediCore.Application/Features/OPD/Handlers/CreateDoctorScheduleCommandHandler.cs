using MediatR;
using MediCore.Application.Features.OPD.Commands;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class CreateDoctorScheduleCommandHandler : IRequestHandler<CreateDoctorScheduleCommand, bool>
    {
        private readonly IDoctorScheduleService _doctorScheduleService;

        public CreateDoctorScheduleCommandHandler(IDoctorScheduleService doctorScheduleService)
        {
            _doctorScheduleService = doctorScheduleService;
        }

        public async Task<bool> Handle(CreateDoctorScheduleCommand request, CancellationToken cancellationToken)
        {
            return await _doctorScheduleService.CreateScheduleAsync(request.DoctorId, request.Date, request.StartTime, request.EndTime, request.SlotDuration);
        }
    }
}
