using MediatR;
using MediCore.Application.Features.Billing.DTOs;

namespace MediCore.Application.Features.Billing.Queries
{
    public class GetPaymentByIdQuery : IRequest<PaymentResponse>
    {
        public string PaymentId { get; set; } = string.Empty;
    }
}
