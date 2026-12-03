using MediatR;
using MediCore.Application.Features.Billing.Commands;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class UpdateInvoiceItemCommandHandler : IRequestHandler<UpdateInvoiceItemCommand, bool>
    {
        private readonly IInvoiceService _invoiceService;

        public UpdateInvoiceItemCommandHandler(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        public async Task<bool> Handle(UpdateInvoiceItemCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new UpdateInvoiceItemRequest
            {
                InvoiceItemId = request.InvoiceItemId,
                Quantity = request.Quantity,
                UnitPrice = request.UnitPrice,
                DiscountAmount = request.DiscountAmount,
                TaxAmount = request.TaxAmount,
                TotalAmount = request.TotalAmount
            };

            return await _invoiceService.UpdateInvoiceItemAsync(requestDto);
        }
    }
}
