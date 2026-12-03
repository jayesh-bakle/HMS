using MediatR;
using MediCore.Application.Features.Laboratory.DTOs;

namespace MediCore.Application.Features.Laboratory.Commands
{
    public class CreateLabSampleCommand : IRequest<string>
    {
        public string LabOrderId { get; set; } = string.Empty;
        public string LabTestId { get; set; } = string.Empty;
        public string SampleType { get; set; } = string.Empty;
        public string ContainerType { get; set; } = string.Empty;
        public string CollectedBy { get; set; } = string.Empty;
        public DateTime? CollectedAt { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
