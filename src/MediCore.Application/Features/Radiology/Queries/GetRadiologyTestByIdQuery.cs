using MediatR;
using MediCore.Application.Features.Radiology.DTOs;

namespace MediCore.Application.Features.Radiology.Queries
{
    public class GetRadiologyTestByIdQuery : IRequest<RadiologyTestResponse>
    {
        public string RadiologyTestId { get; set; } = string.Empty;
    }
}
