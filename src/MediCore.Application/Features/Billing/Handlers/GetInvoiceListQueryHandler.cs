using MediatR;
using MediCore.Application.Features.Billing.Queries;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class GetInvoiceListQueryHandler : IRequestHandler<GetInvoiceListQuery, InvoiceListResponse>
    {
        private readonly IInvoiceService _invoiceService;

        public GetInvoiceListQueryHandler(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        public async Task<InvoiceListResponse> Handle(GetInvoiceListQuery request, CancellationToken cancellationToken)
        {
            return await _invoiceService.GetInvoiceListAsync(request);
        }
    }
}
