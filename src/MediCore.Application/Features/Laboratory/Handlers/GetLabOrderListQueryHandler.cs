using MediatR;
using MediCore.Application.Features.Laboratory.Queries;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class GetLabOrderListQueryHandler : IRequestHandler<GetLabOrderListQuery, LabOrderListResponse>
    {
        private readonly ILabOrderService _labOrderService;

        public GetLabOrderListQueryHandler(ILabOrderService labOrderService)
        {
            _labOrderService = labOrderService;
        }

        public async Task<LabOrderListResponse> Handle(GetLabOrderListQuery request, CancellationToken cancellationToken)
        {
            return await _labOrderService.GetLabOrderListAsync(request);
        }
    }
}
