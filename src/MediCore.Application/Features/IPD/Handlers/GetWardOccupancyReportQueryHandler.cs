using MediatR;
using MediCore.Application.Features.IPD.Queries;
using MediCore.Application.Features.IPD.DTOs;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class GetWardOccupancyReportQueryHandler : IRequestHandler<GetWardOccupancyReportQuery, WardOccupancyReportResponse>
    {
        private readonly IWardService _wardService;

        public GetWardOccupancyReportQueryHandler(IWardService wardService)
        {
            _wardService = wardService;
        }

        public async Task<WardOccupancyReportResponse> Handle(GetWardOccupancyReportQuery request, CancellationToken cancellationToken)
        {
            return await _wardService.GetWardOccupancyReportAsync(request.DepartmentId, request.DateFrom, request.DateTo);
        }
    }
}
