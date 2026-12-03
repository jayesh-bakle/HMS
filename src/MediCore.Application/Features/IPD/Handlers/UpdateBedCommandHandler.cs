using MediatR;
using MediCore.Application.Features.IPD.Commands;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class UpdateBedCommandHandler : IRequestHandler<UpdateBedCommand, bool>
    {
        private readonly IBedService _bedService;

        public UpdateBedCommandHandler(IBedService bedService)
        {
            _bedService = bedService;
        }

        public async Task<bool> Handle(UpdateBedCommand request, CancellationToken cancellationToken)
        {
            return await _bedService.UpdateBedAsync(request.BedId, request.BedNumber, request.BedType, request.BedStatus);
        }
    }
}
