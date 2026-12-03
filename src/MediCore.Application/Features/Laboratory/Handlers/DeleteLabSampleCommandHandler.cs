using MediatR;
using MediCore.Application.Features.Laboratory.Commands;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class DeleteLabSampleCommandHandler : IRequestHandler<DeleteLabSampleCommand, bool>
    {
        private readonly ILabSampleService _labSampleService;

        public DeleteLabSampleCommandHandler(ILabSampleService labSampleService)
        {
            _labSampleService = labSampleService;
        }

        public async Task<bool> Handle(DeleteLabSampleCommand request, CancellationToken cancellationToken)
        {
            return await _labSampleService.DeleteLabSampleAsync(request.LabSampleId);
        }
    }
}
