using MediatR;
using MediCore.Application.Features.Laboratory.Queries;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class GetLabResultsByPatientQueryHandler : IRequestHandler<GetLabResultsByPatientQuery, LabResultListResponse>
    {
        private readonly ILabResultService _labResultService;

        public GetLabResultsByPatientQueryHandler(ILabResultService labResultService)
        {
            _labResultService = labResultService;
        }

        public async Task<LabResultListResponse> Handle(GetLabResultsByPatientQuery request, CancellationToken cancellationToken)
        {
            return await _labResultService.GetLabResultsByPatientAsync(request.PatientId, request.IsAbnormal, request.IsVerified, request.DateFrom, request.DateTo, request.PageNumber, request.PageSize, request.SortBy, request.SortOrder);
        }
    }
}
