using MediatR;
using MediCore.Application.Features.OPD.Commands;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class DeleteDoctorScheduleCommandHandler : IRequestHandler<DeleteDoctorScheduleCommand, bool>
    {
        private readonly IDoctorScheduleService _doctorScheduleService;

        public DeleteDoctorScheduleCommandHandler(IDoctorScheduleService doctorScheduleService)
        {
            _doctorScheduleService = doctorScheduleService;
        }

        public async Task<bool> Handle(DeleteDoctorScheduleCommand request, CancellationToken cancellationToken)
        {
            return await _doctorScheduleService.DeleteScheduleAsync(request.ScheduleId);
        }
    }
}
