using MediatR;
using MediCore.Application.Features.Billing.DTOs;

namespace MediCore.Application.Features.Billing.Commands
{
    public class RefundPaymentCommand : IRequest<bool>
    {
        public string PaymentId { get; set; } = string.Empty;
        public decimal Amount { get; set; } = 0;
        public string Reason { get; set; } = string.Empty;
    }
}
