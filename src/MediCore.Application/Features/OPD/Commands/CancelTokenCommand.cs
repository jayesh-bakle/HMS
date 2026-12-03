using MediatR;
using MediCore.Application.Features.OPD.DTOs;

namespace MediCore.Application.Features.OPD.Commands
{
    public class CancelTokenCommand : IRequest<bool>
    {
        public string TokenId { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }
}
