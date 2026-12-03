using MediatR;
using MediCore.Application.Features.Laboratory.DTOs;

namespace MediCore.Application.Features.Laboratory.Queries
{
    public class GetLabOrdersByPatientQuery : IRequest<LabOrderListResponse>
    {
        public string PatientId { get; set; } = string.Empty;
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string Status { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "OrderDate";
        public string SortOrder { get; set; } = "desc";
    }
}
