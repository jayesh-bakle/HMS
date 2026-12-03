using MediatR;

namespace MediCore.Application.Features.Laboratory.Commands
{
    public class DeleteLabOrderCommand : IRequest<bool>
    {
        public string LabOrderId { get; set; } = string.Empty;
    }
}
