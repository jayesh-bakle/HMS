using MediatR;
using MediCore.Application.Features.IPD.Commands;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class AssignBedCommandHandler : IRequestHandler<AssignBedCommand, bool>
    {
        private readonly IBedService _bedService;

        public AssignBedCommandHandler(IBedService bedService)
        {
            _bedService = bedService;
        }

        public async Task<bool> Handle(AssignBedCommand request, CancellationToken cancellationToken)
        {
            return await _bedService.AssignBedAsync(request.BedId, request.AdmissionId);
        }
    }
}
