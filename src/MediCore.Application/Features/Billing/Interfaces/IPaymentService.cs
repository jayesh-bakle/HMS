using MediCore.Application.Features.Billing.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Interfaces
{
    public interface IPaymentService
    {
        Task<string> CreatePaymentAsync(CreatePaymentRequest request);
        Task<bool> UpdatePaymentAsync(UpdatePaymentRequest request);
        Task<bool> DeletePaymentAsync(string paymentId);
        Task<PaymentResponse> GetPaymentByIdAsync(string paymentId);
        Task<PaymentListResponse> GetPaymentsByInvoiceAsync(string invoiceId);
        Task<PaymentListResponse> GetPaymentsByDateRangeAsync(DateTime dateFrom, DateTime dateTo, string paymentMode, int pageNumber, int pageSize, string sortBy, string sortOrder);
        Task<bool> UpdatePaymentAsync(UpdatePaymentRequest request);
        Task<bool> DeletePaymentAsync(string paymentId);
        Task<bool> RefundPaymentAsync(string paymentId, decimal amount, string reason);
    }
}
