using MediatR;
using MediCore.Application.Features.Billing.DTOs;

namespace MediCore.Application.Features.Billing.Queries
{
    public class GetPaymentsByDateRangeQuery : IRequest<PaymentListResponse>
    {
        public DateTime PaymentDateFrom { get; set; }
        public DateTime PaymentDateTo { get; set; }
        public string PaymentMode { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "PaymentDate";
        public string SortOrder { get; set; } = "desc";
    }
}
