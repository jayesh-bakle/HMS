using MediatR;
using MediCore.Application.Features.Billing.Queries;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class GetInvoicesByPatientQueryHandler : IRequestHandler<GetInvoicesByPatientQuery, InvoiceListResponse>
    {
        private readonly IInvoiceService _invoiceService;

        public GetInvoicesByPatientQueryHandler(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        public async Task<InvoiceListResponse> Handle(GetInvoicesByPatientQuery request, CancellationToken cancellationToken)
        {
            return await _invoiceService.GetInvoicesByPatientAsync(request.PatientId, request.InvoiceDateFrom, request.InvoiceDateTo, request.Status, request.PageNumber, request.PageSize, request.SortBy, request.SortOrder);
        }
    }
}
