using MediatR;
using MediCore.Application.Features.Radiology.DTOs;

namespace MediCore.Application.Features.Radiology.Queries
{
    public class GetRadiologyResultByIdQuery : IRequest<RadiologyResultResponse>
    {
        public string RadiologyResultId { get; set; } = string.Empty.
    }
}
