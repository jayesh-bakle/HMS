using MediatR;
using MediCore.Application.Features.Laboratory.Commands;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class DeleteLabTestCommandHandler : IRequestHandler<DeleteLabTestCommand, bool>
    {
        private readonly ILabTestService _labTestService;

        public DeleteLabTestCommandHandler(ILabTestService labTestService)
        {
            _labTestService = labTestService;
        }

        public async Task<bool> Handle(DeleteLabTestCommand request, CancellationToken cancellationToken)
        {
            return await _labTestService.DeleteLabTestAsync(request.LabTestId);
        }
    }
}
