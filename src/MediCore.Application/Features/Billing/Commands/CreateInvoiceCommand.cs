using MediatR;
using MediCore.Application.Features.Billing.DTOs;

namespace MediCore.Application.Features.Billing.Commands
{
    public class CreateInvoiceCommand : IRequest<string>
    {
        public string PatientId { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;
        public decimal TotalAmount { get; set; } = 0;
        public decimal PaidAmount { get; set; } = 0;
        public decimal BalanceAmount { get; set; } = 0;
        public string Status { get; set; } = "Pending";
        public DateTime? DueDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public List<CreateInvoiceItemRequest> Items { get; set; } = new();
    }
}
