using MediatR;
using MediCore.Application.Features.OPD.DTOs;

namespace MediCore.Application.Features.OPD.Commands
{
    public class CallNextTokenCommand : IRequest<QueueTokenResponse>
    {
        public string DoctorId { get; set; } = string.Empty;
        public DateTime TokenDate { get; set; }
    }
}
