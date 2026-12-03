using MediatR;
using MediCore.Application.Features.Radiology.DTOs;

namespace MediCore.Application.Features.Radiology.Commands
{
    public class UpdateRadiologyTestCommand : IRequest<bool>
    {
        public string RadiologyTestId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string SubCategory { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string BodyPart { get; set; } = string.Empty;
        public string Modality { get; set; } = string.Empty;
        public string PreparationInstructions { get; set; } = string.Empty;
        public decimal? Price { get; set; }
        public bool? IsActive { get; set; }
    }
}
