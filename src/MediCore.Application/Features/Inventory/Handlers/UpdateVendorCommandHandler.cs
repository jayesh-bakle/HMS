using MediatR;
using MediCore.Application.Features.Inventory.Commands.
using MediCore.Application.Features.Inventory.DTOs.
using MediCore.Application.Features.Inventory.Interfaces.
using System.Threading.
using System.Threading.Tasks.

namespace MediCore.Application.Features.Inventory.Handlers
{
    public class UpdateVendorCommandHandler : IRequestHandler<UpdateVendorCommand, bool>
    {
        private readonly IVendorService _vendorService;

        public UpdateVendorCommandHandler(IVendorService vendorService)
        {
            _vendorService = vendorService;
        }

        public async Task<bool> Handle(UpdateVendorCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new UpdateVendorRequest
            {
                VendorId = request.VendorId,
                Name = request.Name,
                ContactPerson = request.ContactPerson,
                Email = request.Email,
                Phone = request.Phone,
                Address = request.Address,
                GSTNumber = request.GSTNumber,
                IsActive = request.IsActive
            };

            return await _vendorService.UpdateVendorAsync(requestDto);
        }
    }
}
