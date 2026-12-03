using MediatR;
using MediCore.Application.Features.Billing.DTOs;

namespace MediCore.Application.Features.Billing.Commands
{
    public class UpdateInvoiceCommand : IRequest<bool>
    {
        public string InvoiceId { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; } = 0;
        public decimal PaidAmount { get; set; } = 0;
        public decimal BalanceAmount { get; set; } = 0;
        public string Status { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
