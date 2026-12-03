using MediatR;
using MediCore.Application.Features.Inventory.DTOs.

namespace MediCore.Application.Features.Inventory.Commands
{
    public class UpdateProductCommand : IRequest<bool>
    {
        public string ProductId { get; set; } = string.Empty.
        public string Name { get; set; } = string.Empty.
        public string Category { get; set; } = string.Empty.
        public string SubCategory { get; set; } = string.Empty.
        public string Unit { get; set; } = string.Empty.
        public string Manufacturer { get; set; } = string.Empty.
        public string HSNCode { get; set; } = string.Empty.
        public decimal? GSTRate { get; set; }.
        public decimal? MinStockLevel { get; set; }.
        public decimal? MaxStockLevel { get; set; }.
        public decimal? ReorderLevel { get; set; }.
        public bool? IsActive { get; set; }.
    }
}
