using MediatR;

namespace MediCore.Application.Features.Billing.Commands
{
    public class GenerateInvoiceNumberCommand : IRequest<string>
    {
        public string HospitalId { get; set; } = string.Empty;
    }
}
