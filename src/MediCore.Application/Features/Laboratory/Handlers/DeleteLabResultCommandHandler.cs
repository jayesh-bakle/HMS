using MediatR;
using MediCore.Application.Features.Laboratory.Commands;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class DeleteLabResultCommandHandler : IRequestHandler<DeleteLabResultCommand, bool>
    {
        private readonly ILabResultService _labResultService;

        public DeleteLabResultCommandHandler(ILabResultService labResultService)
        {
            _labResultService = labResultService;
        }

        public async Task<bool> Handle(DeleteLabResultCommand request, CancellationToken cancellationToken)
        {
            return await _labResultService.DeleteLabResultAsync(request.LabResultId);
        }
    }
}
