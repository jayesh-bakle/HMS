using MediatR;
using MediCore.Application.Features.Laboratory.Commands;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class DeleteLabOrderCommandHandler : IRequestHandler<DeleteLabOrderCommand, bool>
    {
        private readonly ILabOrderService _labOrderService;

        public DeleteLabOrderCommandHandler(ILabOrderService labOrderService)
        {
            _labOrderService = labOrderService;
        }

        public async Task<bool> Handle(DeleteLabOrderCommand request, CancellationToken cancellationToken)
        {
            return await _labOrderService.DeleteLabOrderAsync(request.LabOrderId);
        }
    }
}
