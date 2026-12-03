using MediatR;
using MediCore.Application.Features.Radiology.DTOs;

namespace MediCore.Application.Features.Radiology.Queries
{
    public class GetRadiologyOrderByIdQuery : IRequest<RadiologyOrderResponse>
    {
        public string RadiologyOrderId { get; set; } = string.Empty;
    }
}
