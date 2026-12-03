using MediatR;
using MediCore.Application.Features.Billing.Queries;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class GetPaymentByIdQueryHandler : IRequestHandler<GetPaymentByIdQuery, PaymentResponse>
    {
        private readonly IPaymentService _paymentService;

        public GetPaymentByIdQueryHandler(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        public async Task<PaymentResponse> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _paymentService.GetPaymentByIdAsync(request.PaymentId);
        }
    }
}
