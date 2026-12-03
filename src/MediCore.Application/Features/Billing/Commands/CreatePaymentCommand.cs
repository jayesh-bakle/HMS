using MediatR;
using MediCore.Application.Features.Billing.DTOs;

namespace MediCore.Application.Features.Billing.Commands
{
    public class CreatePaymentCommand : IRequest<string>
    {
        public string InvoiceId { get; set; } = string.Empty;
        public decimal Amount { get; set; } = 0;
        public string PaymentMode { get; set; } = string.Empty;
        public string ReferenceNumber { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
