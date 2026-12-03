using MediatR;
using MediCore.Application.Features.Laboratory.Commands;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class UpdateLabOrderCommandHandler : IRequestHandler<UpdateLabOrderCommand, bool>
    {
        private readonly ILabOrderService _labOrderService;

        public UpdateLabOrderCommandHandler(ILabOrderService labOrderService)
        {
            _labOrderService = labOrderService;
        }

        public async Task<bool> Handle(UpdateLabOrderCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new UpdateLabOrderRequest
            {
                LabOrderId = request.LabOrderId,
                Status = request.Status,
                Priority = request.Priority,
                Notes = request.Notes
            };

            return await _labOrderService.UpdateLabOrderAsync(requestDto);
        }
    }
}
