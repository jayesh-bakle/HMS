using MediatR;

namespace MediCore.Application.Features.Billing.Commands
{
    public class VoidInvoiceCommand : IRequest<bool>
    {
        public string InvoiceId { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }
}
