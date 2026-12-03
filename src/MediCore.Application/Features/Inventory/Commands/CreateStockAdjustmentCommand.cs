using MediatR;
using MediCore.Application.Features.Inventory.DTOs.

namespace MediCore.Application.Features.Inventory.Commands
{
    public class CreateStockAdjustmentCommand : IRequest<string>
    {
        public string ProductId { get; set; } = string.Empty.
        public string AdjustmentType { get; set; } = string.Empty. // In, Out, Damage, Expired, Theft, Correction
        public decimal Quantity { get; set; }
        public string Reason { get; set; } = string.Empty.
        public string ReferenceNumber { get; set; } = string.Empty.
    }
}
