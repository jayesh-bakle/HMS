using MediatR;
using MediCore.Application.Features.Billing.Commands;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class CreateInvoiceItemCommandHandler : IRequestHandler<CreateInvoiceItemCommand, string>
    {
        private readonly IInvoiceService _invoiceService;

        public CreateInvoiceItemCommandHandler(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        public async Task<string> Handle(CreateInvoiceItemCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreateInvoiceItemRequest
            {
                InvoiceId = request.InvoiceId,
                ItemType = request.ItemType,
                ItemId = request.ItemId,
                Description = request.Description,
                Quantity = request.Quantity,
                UnitPrice = request.UnitPrice,
                DiscountAmount = request.DiscountAmount,
                TaxAmount = request.TaxAmount,
                TotalAmount = request.TotalAmount
            };

            return await _invoiceService.CreateInvoiceItemAsync(requestDto);
        }
    }
}
