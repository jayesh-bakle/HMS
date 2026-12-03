using MediatR;
using MediCore.Application.Features.Inventory.DTOs;

namespace MediCore.Application.Features.Inventory.Commands
{
    public class CreateProductCommand : IRequest<string>
    {
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string SubCategory { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string HSNCode { get; set; } = string.Empty;
        public decimal GSTRate { get; set; } = 0;
        public decimal MinStockLevel { get; set; } = 0;
        public decimal MaxStockLevel { get; set; } = 0;
        public decimal ReorderLevel { get; set; } = 0;
        public bool IsActive { get; set; } = true;
    }
}
