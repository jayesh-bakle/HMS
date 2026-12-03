using MediatR;
using MediCore.Application.Features.OPD.DTOs;

namespace MediCore.Application.Features.OPD.Queries
{
    public class GetDoctorScheduleQuery : IRequest<DoctorScheduleResponse>
    {
        public string DoctorId { get; set; } = string.Empty;
        public DateTime Date { get; set; }
    }
}
