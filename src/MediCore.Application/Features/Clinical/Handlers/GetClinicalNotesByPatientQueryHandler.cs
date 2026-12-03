using MediatR;
using MediCore.Application.Features.Clinical.Queries;
using MediCore.Application.Features.Clinical.DTOs;
using MediCore.Application.Features.Clinical.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Handlers
{
    public class GetClinicalNotesByPatientQueryHandler : IRequestHandler<GetClinicalNotesByPatientQuery, ClinicalNoteListResponse>
    {
        private readonly IClinicalService _clinicalService;

        public GetClinicalNotesByPatientQueryHandler(IClinicalService clinicalService)
        {
            _clinicalService = clinicalService;
        }

        public async Task<ClinicalNoteListResponse> Handle(GetClinicalNotesByPatientQuery request, CancellationToken cancellationToken)
        {
            return await _clinicalService.GetClinicalNotesByPatientAsync(request.PatientId, request.DateFrom, request.DateTo, request.Status, request.Tags, request.PageNumber, request.PageSize, request.SortBy, request.SortOrder);
        }
    }
}
