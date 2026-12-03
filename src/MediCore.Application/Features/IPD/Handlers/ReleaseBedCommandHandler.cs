using MediatR;
using MediCore.Application.Features.IPD.Commands;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class ReleaseBedCommandHandler : IRequestHandler<ReleaseBedCommand, bool>
    {
        private readonly IBedService _bedService;

        public ReleaseBedCommandHandler(IBedService bedService)
        {
            _bedService = bedService;
        }

        public async Task<bool> Handle(ReleaseBedCommand request, CancellationToken cancellationToken)
        {
            return await _bedService.ReleaseBedAsync(request.BedId);
        }
    }
}
