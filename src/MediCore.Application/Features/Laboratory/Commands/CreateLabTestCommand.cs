using MediatR;
using MediCore.Application.Features.Laboratory.DTOs;

namespace MediCore.Application.Features.Laboratory.Commands
{
    public class CreateLabTestCommand : IRequest<string>
    {
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string SubCategory { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal? ReferenceRangeMin { get; set; }
        public decimal? ReferenceRangeMax { get; set; }
        public string ReferenceUnit { get; set; } = string.Empty;
        public string NormalRangeText { get; set; } = string.Empty;
        public decimal Price { get; set; } = 0;
        public bool IsActive { get; set; } = true;
    }
}
