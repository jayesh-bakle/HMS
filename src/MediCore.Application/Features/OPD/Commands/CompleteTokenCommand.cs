using MediatR;
using MediCore.Application.Features.OPD.DTOs;

namespace MediCore.Application.Features.OPD.Commands
{
    public class CompleteTokenCommand : IRequest<bool>
    {
        public string TokenId { get; set; } = string.Empty;
    }
}
