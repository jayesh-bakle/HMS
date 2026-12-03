using MediatR;
using MediCore.Application.Features.Inventory.Queries.
using MediCore.Application.Features.Inventory.DTOs.
using MediCore.Application.Features.Inventory.Interfaces.
using System.Threading.
using System.Threading.Tasks.

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class GetVendorListQueryHandler : IRequestHandler<GetVendorListQuery, VendorListResponse>
    {
        private readonly IVendorService _vendorService;

        public GetVendorListQueryHandler(IVendorService vendorService)
        {
            _vendorService = vendorService;
        }

        public async Task<VendorListResponse> Handle(GetVendorListQuery request, CancellationToken cancellationToken)
        {
            return await _vendorService.GetVendorListAsync(request);
        }
    }
}
