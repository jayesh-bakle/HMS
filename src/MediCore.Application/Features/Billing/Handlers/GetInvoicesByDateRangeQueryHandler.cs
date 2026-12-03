using MediatR;
using MediCore.Application.Features.Billing.Queries;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class GetInvoicesByDateRangeQueryHandler : IRequestHandler<GetInvoicesByDateRangeQuery, InvoiceListResponse>
    {
        private readonly IInvoiceService _invoiceService;

        public GetInvoicesByDateRangeQueryHandler(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        public async Task<InvoiceListResponse> Handle(GetInvoicesByDateRangeQuery request, CancellationToken cancellationToken)
        {
            return await _invoiceService.GetInvoicesByDateRangeAsync(request.DateFrom, request.DateTo, request.Status, request.PageNumber, request.PageSize, request.SortBy, request.SortOrder);
        }
    }
}
