using MediCore.Application.Features.Billing.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Interfaces
{
    public interface IInvoiceItemService
    {
        Task<string> CreateInvoiceItemAsync(CreateInvoiceItemRequest request);
        Task<bool> UpdateInvoiceItemAsync(UpdateInvoiceItemRequest request);
        Task<bool> DeleteInvoiceItemAsync(string invoiceItemId);
    }
}
