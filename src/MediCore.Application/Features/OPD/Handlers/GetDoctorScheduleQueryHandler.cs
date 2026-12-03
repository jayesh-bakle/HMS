using MediatR;
using MediCore.Application.Features.OPD.Queries;
using MediCore.Application.Features.OPD.DTOs;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class GetDoctorScheduleQueryHandler : IRequestHandler<GetDoctorScheduleQuery, DoctorScheduleResponse>
    {
        private readonly IDoctorScheduleService _doctorScheduleService;

        public GetDoctorScheduleQueryHandler(IDoctorScheduleService doctorScheduleService)
        {
            _doctorScheduleService = doctorScheduleService;
        }

        public async Task<DoctorScheduleResponse> Handle(GetDoctorScheduleQuery request, CancellationToken cancellationToken)
        {
            return await _doctorScheduleService.GetScheduleAsync(request.DoctorId, request.Date);
        }
    }
}
