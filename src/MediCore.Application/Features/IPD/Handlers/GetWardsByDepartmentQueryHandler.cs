using MediatR;
using MediCore.Application.Features.IPD.Queries;
using MediCore.Application.Features.IPD.DTOs;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class GetWardsByDepartmentQueryHandler : IRequestHandler<GetWardsByDepartmentQuery, WardListResponse>
    {
        private readonly IWardService _wardService;

        public GetWardsByDepartmentQueryHandler(IWardService wardService)
        {
            _wardService = wardService;
        }

        public async Task<WardListResponse> Handle(GetWardsByDepartmentQuery request, CancellationToken cancellationToken)
        {
            return await _wardService.GetWardsByDepartmentAsync(request.DepartmentId, request.WardType, request.Status);
        }
    }
}
