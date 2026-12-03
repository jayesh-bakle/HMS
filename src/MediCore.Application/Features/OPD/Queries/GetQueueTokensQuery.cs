using MediatR;
using MediCore.Application.Features.OPD.DTOs;

namespace MediCore.Application.Features.OPD.Queries
{
    public class GetQueueTokensQuery : IRequest<QueueTokenListResponse>
    {
        public string DoctorId { get; set; } = string.Empty;
        public DateTime TokenDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
