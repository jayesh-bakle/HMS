using MediatR;
using MediCore.Application.Features.Laboratory.DTOs;

namespace MediCore.Application.Features.Laboratory.Queries
{
    public class GetLabOrderByIdQuery : IRequest<LabOrderResponse>
    {
        public string LabOrderId { get; set; } = string.Empty;
    }
}
