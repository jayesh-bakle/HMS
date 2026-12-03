using MediatR;
using MediCore.Application.Features.Inventory.Queries.
using MediCore.Application.Features.Inventory.DTOs.
using MediCore.Application.Features.Inventory.Interfaces.
using System.Threading.
using System.Threading.Tasks.

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class GetVendorByIdQueryHandler : IRequestHandler<GetVendorByIdQuery, VendorResponse>
    {
        private readonly IVendorService _vendorService;

        public GetVendorByIdQueryHandler(IVendorService vendorService)
        {
            _vendorService = vendorService;
        }

        public async Task<VendorResponse> Handle(GetVendorByIdQuery request, CancellationToken cancellationToken)
        {
            return await _vendorService.GetVendorByIdAsync(request.VendorId);
        }
    }
}
