using MediatR;
using MediCore.Application.Features.Laboratory.Queries;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class GetLabResultsByDoctorQueryHandler : IRequestHandler<GetLabResultsByDoctorQuery, LabResultListResponse>
    {
        private readonly ILabResultService _labResultService;

        public GetLabResultsByDoctorQueryHandler(ILabResultService labResultService)
        {
            _labResultService = labResultService;
        }

        public async Task<LabResultListResponse> Handle(GetLabResultsByDoctorQuery request, CancellationToken cancellationToken)
        {
            return await _labResultService.GetLabResultsByDoctorAsync(request.DoctorId, request.DateFrom, request.DateTo, request.IsAbnormal, request.IsVerified, request.PageNumber, request.PageSize, request.SortBy, request.SortOrder);
        }
    }
}
