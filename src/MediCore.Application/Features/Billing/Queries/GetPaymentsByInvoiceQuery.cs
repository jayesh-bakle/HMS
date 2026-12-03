using MediatR;
using MediCore.Application.Features.Billing.DTOs;

namespace MediCore.Application.Features.Billing.Queries
{
    public class GetPaymentsByInvoiceQuery : IRequest<PaymentListResponse>
    {
        public string InvoiceId { get; set; } = string.Empty;
    }
}
