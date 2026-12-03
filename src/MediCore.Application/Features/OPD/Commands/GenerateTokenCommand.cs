using MediatR;
using MediCore.Application.Features.OPD.DTOs;

namespace MediCore.Application.Features.OPD.Commands
{
    public class GenerateTokenCommand : IRequest<TokenResponse>
    {
        public string AppointmentId { get; set; } = string.Empty;
    }
}
