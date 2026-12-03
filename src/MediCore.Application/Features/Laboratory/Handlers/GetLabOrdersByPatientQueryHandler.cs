using MediatR;
using MediCore.Application.Features.Laboratory.Queries;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class GetLabOrdersByPatientQueryHandler : IRequestHandler<GetLabOrdersByPatientQuery, LabOrderListResponse>
    {
        private readonly ILabOrderService _labOrderService;

        public GetLabOrdersByPatientQueryHandler(ILabOrderService labOrderService)
        {
            _labOrderService = labOrderService;
        }

        public async Task<LabOrderListResponse> Handle(GetLabOrdersByPatientQuery request, CancellationToken cancellationToken)
        {
            return await _labOrderService.GetLabOrdersByPatientAsync(request.PatientId, request.DateFrom, request.DateTo, request.Status, request.PageNumber, request.PageSize, request.SortBy, request.SortOrder);
        }
    }
}
