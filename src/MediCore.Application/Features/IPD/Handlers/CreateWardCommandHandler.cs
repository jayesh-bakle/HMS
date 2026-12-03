using MediatR;
using MediCore.Application.Features.IPD.Commands;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class CreateWardCommandHandler : IRequestHandler<CreateWardCommand, string>
    {
        private readonly IWardService _wardService;

        public CreateWardCommandHandler(IWardService wardService)
        {
            _wardService = wardService;
        }

        public async Task<string> Handle(CreateWardCommand request, CancellationToken cancellationToken)
        {
            return await _wardService.CreateWardAsync(request.DepartmentId, request.Name, request.WardType, request.TotalBeds, request.OccupiedBeds, request.AvailableBeds, request.ReservedBeds, request.MaintenanceBeds);
        }
    }
}
