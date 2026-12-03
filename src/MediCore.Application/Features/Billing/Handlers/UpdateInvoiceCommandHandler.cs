using MediatR;
using MediCore.Application.Features.Billing.Commands;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class UpdateInvoiceCommandHandler : IRequestHandler<UpdateInvoiceCommand, bool>
    {
        private readonly IInvoiceService _invoiceService;

        public UpdateInvoiceCommandHandler(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        public async Task<bool> Handle(UpdateInvoiceCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new UpdateInvoiceRequest
            {
                InvoiceId = request.InvoiceId,
                TotalAmount = request.TotalAmount,
                PaidAmount = request.PaidAmount,
                BalanceAmount = request.BalanceAmount,
                Status = request.Status,
                DueDate = request.DueDate,
                Notes = request.Notes
            };

            return await _invoiceService.UpdateInvoiceAsync(requestDto);
        }
    }
}
