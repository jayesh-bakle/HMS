using MediatR;
using MediCore.Application.Features.IPD.Commands;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class UpdateWardCommandHandler : IRequestHandler<UpdateWardCommand, bool>
    {
        private readonly IWardService _wardService;

        public UpdateWardCommandHandler(IWardService wardService)
        {
            _wardService = wardService;
        }

        public async Task<bool> Handle(UpdateWardCommand request, CancellationToken cancellationToken)
        {
            return await _wardService.UpdateWardAsync(request.WardId, request.Name, request.WardType, request.TotalBeds, request.OccupiedBeds, request.AvailableBeds, request.ReservedBeds, request.MaintenanceBeds);
        }
    }
}
