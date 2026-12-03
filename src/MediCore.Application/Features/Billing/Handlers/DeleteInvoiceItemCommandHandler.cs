using MediatR;
using MediCore.Application.Features.Billing.Commands;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class DeleteInvoiceItemCommandHandler : IRequestHandler<DeleteInvoiceItemCommand, bool>
    {
        private readonly IInvoiceService _invoiceService;

        public DeleteInvoiceItemCommandHandler(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        public async Task<bool> Handle(DeleteInvoiceItemCommand request, CancellationToken cancellationToken)
        {
            return await _invoiceService.DeleteInvoiceItemAsync(request.InvoiceItemId);
        }
    }
}
