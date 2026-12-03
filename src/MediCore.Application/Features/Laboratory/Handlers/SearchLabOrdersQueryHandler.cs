using MediatR;
using MediCore.Application.Features.Laboratory.Queries;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class SearchLabOrdersQueryHandler : IRequestHandler<SearchLabOrdersQuery, LabOrderListResponse>
    {
        private readonly ILabOrderService _labOrderService;

        public SearchLabOrdersQueryHandler(ILabOrderService labOrderService)
        {
            _labOrderService = labOrderService;
        }

        public async Task<LabOrderListResponse> Handle(SearchLabOrdersQuery request, CancellationToken cancellationToken)
        {
            return await _labOrderService.SearchLabOrdersAsync(request.SearchTerm, request.PatientId, request.DoctorId, request.DateFrom, request.DateTo, request.Status, request.Priority, request.PageNumber, request.PageSize, request.SortBy, request.SortOrder);
        }
    }
}
