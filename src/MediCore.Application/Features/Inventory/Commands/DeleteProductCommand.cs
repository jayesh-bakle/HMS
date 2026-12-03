using MediatR;

namespace MediCore.Application.Features.Inventory.Commands
{
    public class DeleteProductCommand : IRequest<bool>
    {
        public string ProductId { get; set; } = string.Empty;
    }
}
