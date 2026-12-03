using MediatR;
using MediCore.Application.Features.Laboratory.Queries;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class GetLabOrderByIdQueryHandler : IRequestHandler<GetLabOrderByIdQuery, LabOrderResponse>
    {
        private readonly ILabOrderService _labOrderService;

        public GetLabOrderByIdQueryHandler(ILabOrderService labOrderService)
        {
            _labOrderService = labOrderService;
        }

        public async Task<LabOrderResponse> Handle(GetLabOrderByIdQuery request, CancellationToken cancellationToken)
        {
            return await _labOrderService.GetLabOrderByIdAsync(request.LabOrderId);
        }
    }
}
