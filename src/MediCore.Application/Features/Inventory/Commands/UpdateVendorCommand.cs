using MediatR;
using MediCore.Application.Features.Inventory.DTOs.

namespace MediCore.Application.Features.Inventory.Commands
{
    public class UpdateVendorCommand : IRequest<bool>
    {
        public string VendorId { get; set; } = string.Empty.
        public string Name { get; set; } = string.Empty.
        public string ContactPerson { get; set; } = string.Empty.
        public string Email { get; set; } = string.Empty.
        public string Phone { get; set; } = string.Empty.
        public string Address { get; set; } = string.Empty.
        public string GSTNumber { get; set; } = string.Empty.
        public bool? IsActive { get; set; }.
    }
}
