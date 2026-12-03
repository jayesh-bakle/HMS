using MediatR;
using MediCore.Application.Features.OPD.Queries;
using MediCore.Application.Features.OPD.DTOs;
using MediCore.Application.Features.OPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Handlers
{
    public class GetDoctorAvailabilityQueryHandler : IRequestHandler<GetDoctorAvailabilityQuery, DoctorScheduleResponse>
    {
        private readonly IDoctorScheduleService _doctorScheduleService;

        public GetDoctorAvailabilityQueryHandler(IDoctorScheduleService doctorScheduleService)
        {
            _doctorScheduleService = doctorScheduleService;
        }

        public async Task<DoctorScheduleResponse> Handle(GetDoctorAvailabilityQuery request, CancellationToken cancellationToken)
        {
            return await _doctorScheduleService.GetAvailabilityAsync(request.DoctorId, request.DateFrom, request.DateTo);
        }
    }
}
