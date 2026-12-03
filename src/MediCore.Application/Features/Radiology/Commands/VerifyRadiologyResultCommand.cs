using MediatR;
using MediCore.Application.Features.Radiology.DTOs;

namespace MediCore.Application.Features.Radiology.Commands
{
    public class VerifyRadiologyResultCommand : IRequest<bool>
    {
        public string RadiologyResultId { get; set; } = string.Empty;
        public string VerifiedBy { get; set; } = string.Empty;
    }
}
