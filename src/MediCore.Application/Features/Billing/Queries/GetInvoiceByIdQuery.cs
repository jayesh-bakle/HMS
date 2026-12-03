using MediatR;
using MediCore.Application.Features.Billing.DTOs;

namespace MediCore.Application.Features.Billing.Queries
{
    public class GetInvoiceByIdQuery : IRequest<InvoiceResponse>
    {
        public string InvoiceId { get; set; } = string.Empty;
    }
}
