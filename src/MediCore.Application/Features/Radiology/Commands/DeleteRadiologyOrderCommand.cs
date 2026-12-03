using MediatR;

namespace MediCore.Application.Features.Radiology.Commands
{
    public class DeleteRadiologyOrderCommand : IRequest<bool>
    {
        public string RadiologyOrderId { get; set; } = string.Empty;
    }
}
