using MediatR;
using MediCore.Application.Features.OPD.DTOs;

namespace MediCore.Application.Features.OPD.Queries
{
    public class GetQueueStatisticsQuery : IRequest<QueueTokenListResponse>
    {
        public string DoctorId { get; set; } = string.Empty;
        public DateTime TokenDate { get; set; }
    }
}
