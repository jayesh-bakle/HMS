using MediatR;
using MediCore.Application.Features.Inventory.DTOs;

namespace MediCore.Application.Features.Inventory.Queries
{
    public class GetProductByIdQuery : IRequest<ProductResponse>
    {
        public string ProductId { get; set; } = string.Empty;
    }
}
