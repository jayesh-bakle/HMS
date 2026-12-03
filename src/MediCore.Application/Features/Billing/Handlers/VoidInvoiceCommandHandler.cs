using MediatR;
using MediCore.Application.Features.Billing.Commands;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class VoidInvoiceCommandHandler : IRequestHandler<VoidInvoiceCommand, bool>
    {
        private readonly IInvoiceService _invoiceService;

        public VoidInvoiceCommandHandler(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        public async Task<bool> Handle(VoidInvoiceCommand request, CancellationToken cancellationToken)
        {
            return await _invoiceService.VoidInvoiceAsync(request.InvoiceId, request.Reason);
        }
    }
}
