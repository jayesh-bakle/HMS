using MediatR;
using MediCore.Application.Features.Billing.Queries;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class GetPaymentsByDateRangeQueryHandler : IRequestHandler<GetPaymentsByDateRangeQuery, PaymentListResponse>
    {
        private readonly IPaymentService _paymentService;

        public GetPaymentsByDateRangeQueryHandler(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        public async Task<PaymentListResponse> Handle(GetPaymentsByDateRangeQuery request, CancellationToken cancellationToken)
        {
            return await _paymentService.GetPaymentsByDateRangeAsync(request.PaymentDateFrom, request.PaymentDateTo, request.PaymentMode, request.PageNumber, request.PageSize, request.SortBy, request.SortOrder);
        }
    }
}
