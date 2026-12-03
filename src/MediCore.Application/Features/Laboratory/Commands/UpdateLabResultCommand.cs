using MediatR;
using MediCore.Application.Features.Laboratory.DTOs;

namespace MediCore.Application.Features.Laboratory.Commands
{
    public class UpdateLabResultCommand : IRequest<bool>
    {
        public string LabResultId { get; set; } = string.Empty;
        public string ResultValue { get; set; } = string.Empty;
        public string ResultText { get; set; } = string.Empty;
        public bool IsAbnormal { get; set; } = false;
        public bool IsVerified { get; set; } = false;
        public string VerifiedBy { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
