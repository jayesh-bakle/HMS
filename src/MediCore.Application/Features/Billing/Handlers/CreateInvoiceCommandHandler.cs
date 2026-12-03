using MediatR;
using MediCore.Application.Features.Billing.Commands;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class CreateInvoiceCommandHandler : IRequestHandler<CreateInvoiceCommand, string>
    {
        private readonly IInvoiceService _invoiceService;

        public CreateInvoiceCommandHandler(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        public async Task<string> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreateInvoiceRequest
            {
                PatientId = request.PatientId,
                InvoiceNumber = request.InvoiceNumber,
                InvoiceDate = request.InvoiceDate,
                TotalAmount = request.TotalAmount,
                PaidAmount = request.PaidAmount,
                BalanceAmount = request.BalanceAmount,
                Status = request.Status,
                DueDate = request.DueDate,
                Notes = request.Notes,
                Items = request.Items
            };

            return await _invoiceService.CreateInvoiceAsync(requestDto);
        }
    }
}
