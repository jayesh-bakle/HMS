using MediatR;
using MediCore.Application.Features.Laboratory.DTOs;

namespace MediCore.Application.Features.Laboratory.Commands
{
    public class CreateLabResultCommand : IRequest<string>
    {
        public string LabOrderItemId { get; set; } = string.Empty;
        public string LabSampleId { get; set; } = string.Empty;
        public string ResultValue { get; set; } = string.Empty;
        public string ResultText { get; set; } = string.Empty;
        public bool IsAbnormal { get; set; } = false;
        public string VerifiedBy { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
