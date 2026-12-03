using MediatR;
using MediCore.Application.Features.Inventory.Commands.
using MediCore.Application.Features.Inventory.Interfaces.
using System.Threading.
using System.Threading.Tasks.

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class DeleteVendorCommandHandler : IRequestHandler<DeleteVendorCommand, bool>
    {
        private readonly IVendorService _vendorService;

        public DeleteVendorCommandHandler(IVendorService vendorService)
        {
            _vendorService = vendorService;
        }

        public async Task<bool> Handle(DeleteVendorCommand request, CancellationToken cancellationToken)
        {
            return await _vendorService.DeleteVendorAsync(request.VendorId);
        }
    }
}
