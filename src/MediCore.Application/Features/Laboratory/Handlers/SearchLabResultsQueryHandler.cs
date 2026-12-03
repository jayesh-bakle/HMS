using MediatR;
using MediCore.Application.Features.Laboratory.Queries;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class SearchLabResultsQueryHandler : IRequestHandler<SearchLabResultsQuery, LabResultListResponse>
    {
        private readonly ILabResultService _labResultService;

        public SearchLabResultsQueryHandler(ILabResultService labResultService)
        {
            _labResultService = labResultService;
        }

        public async Task<LabResultListResponse> Handle(SearchLabResultsQuery request, CancellationToken cancellationToken)
        {
            return await _labResultService.SearchLabResultsAsync(request.SearchTerm, request.PatientId, request.DoctorId, request.LabTestId, request.IsAbnormal, request.IsVerified, request.DateFrom, request.DateTo, request.PageNumber, request.PageSize, request.SortBy, request.SortOrder);
        }
    }
}
