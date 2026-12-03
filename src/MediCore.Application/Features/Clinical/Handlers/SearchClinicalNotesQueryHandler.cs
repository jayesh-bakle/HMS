using MediatR;
using MediCore.Application.Features.Clinical.Queries;
using MediCore.Application.Features.Clinical.DTOs;
using MediCore.Application.Features.Clinical.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Handlers
{
    public class SearchClinicalNotesQueryHandler : IRequestHandler<SearchClinicalNotesQuery, ClinicalNoteListResponse>
    {
        private readonly IClinicalService _clinicalService;

        public SearchClinicalNotesQueryHandler(IClinicalService clinicalService)
        {
            _clinicalService = clinicalService;
        }

        public async Task<ClinicalNoteListResponse> Handle(SearchClinicalNotesQuery request, CancellationToken cancellationToken)
        {
            return await _clinicalService.SearchClinicalNotesAsync(request.SearchTerm, request.PatientId, request.DoctorId, request.DateFrom, request.DateTo, request.Status, request.Tags, request.PageNumber, request.PageSize, request.SortBy, request.SortOrder);
        }
    }
}
