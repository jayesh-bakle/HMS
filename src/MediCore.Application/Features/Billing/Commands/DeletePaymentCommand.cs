using MediatR;

namespace MediCore.Application.Features.Billing.Commands
{
    public class DeletePaymentCommand : IRequest<bool>
    {
        public string PaymentId { get; set; } = string.Empty;
    }
}
