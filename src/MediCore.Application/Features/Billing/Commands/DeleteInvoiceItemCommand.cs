using MediatR;

namespace MediCore.Application.Features.Billing.Commands
{
    public class DeleteInvoiceItemCommand : IRequest<bool>
    {
        public string InvoiceItemId { get; set; } = string.Empty;
    }
}
