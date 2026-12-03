using MediatR;

namespace MediCore.Application.Features.Billing.Commands
{
    public class DeleteInvoiceCommand : IRequest<bool>
    {
        public string InvoiceId { get; set; } = string.Empty;
    }
}
