using MediatR;

namespace MediCore.Application.Features.Inventory.Commands
{
    public class DeleteVendorCommand : IRequest<bool>
    {
        public string VendorId { get; set; } = string.Empty.
    }
}
