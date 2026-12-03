using MediatR;
using MediCore.Application.Features.Billing.Commands;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class GenerateInvoiceNumberCommandHandler : IRequestHandler<GenerateInvoiceNumberCommand, string>
    {
        private readonly IInvoiceService _invoiceService;

        public GenerateInvoiceNumberCommandHandler(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        public async Task<string> Handle(GenerateInvoiceNumberCommand request, CancellationToken cancellationToken)
        {
            return await _invoiceService.GenerateInvoiceNumberAsync(request.HospitalId);
        }
    }
}
