using MediatR;
using MediCore.Application.Features.Billing.Queries;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class GetPaymentsByInvoiceQueryHandler : IRequestHandler<GetPaymentsByInvoiceQuery, PaymentListResponse>
    {
        private readonly IPaymentService _paymentService;

        public GetPaymentsByInvoiceQueryHandler(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        public async Task<PaymentListResponse> Handle(GetPaymentsByInvoiceQuery request, CancellationToken cancellationToken)
        {
            return await _paymentService.GetPaymentsByInvoiceAsync(request.InvoiceId);
        }
    }
}
