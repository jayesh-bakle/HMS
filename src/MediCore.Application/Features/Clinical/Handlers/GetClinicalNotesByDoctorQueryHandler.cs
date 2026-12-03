using MediatR;
using MediCore.Application.Features.Clinical.Queries;
using MediCore.Application.Features.Clinical.DTOs;
using MediCore.Application.Features.Clinical.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Handlers
{
    public class GetClinicalNotesByDoctorQueryHandler : IRequestHandler<GetClinicalNotesByDoctorQuery, ClinicalNoteListResponse>
    {
        private readonly IClinicalService _clinicalService;

        public GetClinicalNotesByDoctorQueryHandler(IClinicalService clinicalService)
        {
            _clinicalService = clinicalService;
        }

        public async Task<ClinicalNoteListResponse> Handle(GetClinicalNotesByDoctorQuery request, CancellationToken cancellationToken)
        {
            return await _clinicalService.GetClinicalNotesByDoctorAsync(request.DoctorId, request.DateFrom, request.DateTo, request.Status, request.PageNumber, request.PageSize, request.SortBy, request.SortOrder);
        }
    }
}
