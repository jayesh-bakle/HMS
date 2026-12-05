using MediCore.Application.Features.Billing.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Interfaces
{
    public interface IInvoiceService
    {
        Task<InvoiceResponse> CreateInvoiceAsync(CreateInvoiceRequest request);
        Task<InvoiceResponse?> GetInvoiceByIdAsync(string invoiceId);
        Task<InvoiceResponse?> UpdateInvoiceAsync(string invoiceId, UpdateInvoiceRequest request);
        Task<bool> DeleteInvoiceAsync(string invoiceId);
        Task<InvoiceListResponse> GetInvoicesAsync(InvoiceSearchRequest request);
        Task<CollectionSummaryResponse> GetCollectionSummaryAsync();
    }
    public interface IPaymentService
    {
        Task<PaymentResponse> CreatePaymentAsync(CreatePaymentRequest request);
        Task<PaymentListResponse> GetPaymentsAsync(PaymentSearchRequest request);
    }
}
