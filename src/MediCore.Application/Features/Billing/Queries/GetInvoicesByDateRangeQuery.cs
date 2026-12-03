using MediatR;
using MediCore.Application.Features.Billing.DTOs;

namespace MediCore.Application.Features.Billing.Queries
{
    public class GetInvoicesByDateRangeQuery : IRequest<InvoiceListResponse>
    {
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public string Status { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "InvoiceDate";
        public string SortOrder { get; set; } = "desc";
    }
}
