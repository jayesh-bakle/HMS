using MediatR;
using MediCore.Application.Features.Inventory.DTOs;

namespace MediCore.Application.Features.Inventory.Queries
{
    public class GetVendorByIdQuery : IRequest<VendorResponse>
    {
        public string VendorId { get; set; } = string.Empty;
    }
}
