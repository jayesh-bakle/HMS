using MediatR;
using MediCore.Application.Features.Radiology.DTOs;

namespace MediCore.Application.Features.Radiology.Commands
{
    public class CreateRadiologyReportCommand : IRequest<string>
    {
        public string RadiologyResultId { get; set; } = string.Empty;
        public string ReportedBy { get; set; } = string.Empty;
        public string Findings { get; set; } = string.Empty;
        public string Impression { get; set; } = string.Empty;
        public string Recommendations { get; set; } = string.Empty;
        public string SignedBy { get; set; } = string.Empty;
        public List<string> ImageUrls { get; set; } = new();
    }
}
