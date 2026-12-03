using MediCore.Application.Features.Billing.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Interfaces
{
    public interface IInvoiceService
    {
        Task<string> CreateInvoiceAsync(CreateInvoiceRequest request);
        Task<bool> UpdateInvoiceAsync(UpdateInvoiceRequest request);
        Task<bool> DeleteInvoiceAsync(string invoiceId);
        Task<bool> VoidInvoiceAsync(string invoiceId, string reason);
        Task<InvoiceResponse> GetInvoiceByIdAsync(string invoiceId);
        Task<InvoiceListResponse> GetInvoiceListAsync(InvoiceListRequest request);
        Task<InvoiceListResponse> GetInvoicesByPatientAsync(string patientId, DateTime? dateFrom, DateTime? dateTo, string status, int pageNumber, int pageSize, string sortBy, string sortOrder);
        Task<InvoiceListResponse> GetInvoicesByDateRangeAsync(DateTime dateFrom, DateTime dateTo, string status, int pageNumber, int pageSize, string sortBy, string sortOrder);
        Task<string> GenerateInvoiceNumberAsync(string hospitalId);
        Task<string> CreateInvoiceItemAsync(CreateInvoiceItemRequest request);
        Task<bool> UpdateInvoiceItemAsync(UpdateInvoiceItemRequest request);
        Task<bool> DeleteInvoiceItemAsync(string invoiceItemId);
        Task<bool> VoidInvoiceAsync(string invoiceId, string reason);
    }
}
