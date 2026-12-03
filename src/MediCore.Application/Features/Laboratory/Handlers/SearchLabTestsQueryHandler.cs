using MediatR;
using MediCore.Application.Features.Laboratory.Queries;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class SearchLabTestsQueryHandler : IRequestHandler<SearchLabTestsQuery, LabTestListResponse>
    {
        private readonly ILabTestService _labTestService;

        public SearchLabTestsQueryHandler(ILabTestService labTestService)
        {
            _labTestService = labTestService;
        }

        public async Task<LabTestListResponse> Handle(SearchLabTestsQuery request, CancellationToken cancellationToken)
        {
            return await _labTestService.SearchLabTestsAsync(request.SearchTerm, request.Category, request.SubCategory, request.IsActive, request.PageNumber, request.PageSize, request.SortBy, request.SortOrder);
        }
    }
}
