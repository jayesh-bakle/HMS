using MediatR;
using MediCore.Application.Features.IPD.Commands;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class CreateBedCommandHandler : IRequestHandler<CreateBedCommand, string>
    {
        private readonly IBedService _bedService;

        public CreateBedCommandHandler(IBedService bedService)
        {
            _bedService = bedService;
        }

        public async Task<string> Handle(CreateBedCommand request, CancellationToken cancellationToken)
        {
            return await _bedService.CreateBedAsync(request.WardId, request.BedNumber, request.BedType, request.BedStatus);
        }
    }
}
