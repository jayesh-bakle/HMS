using MediatR;
using MediCore.Application.Features.Laboratory.DTOs;

namespace MediCore.Application.Features.Laboratory.Commands
{
    public class VerifyLabResultCommand : IRequest<bool>
    {
        public string LabResultId { get; set; } = string.Empty;
        public string VerifiedBy { get; set; } = string.Empty;
    }
}
