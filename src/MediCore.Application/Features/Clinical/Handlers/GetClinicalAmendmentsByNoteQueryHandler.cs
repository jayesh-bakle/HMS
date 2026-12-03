using MediatR;
using MediCore.Application.Features.Clinical.Queries;
using MediCore.Application.Features.Clinical.DTOs;
using MediCore.Application.Features.Clinical.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Handlers
{
    public class GetClinicalAmendmentsByNoteQueryHandler : IRequestHandler<GetClinicalAmendmentsByNoteQuery, ClinicalAmendmentListResponse>
    {
        private readonly IClinicalService _clinicalService;

        public GetClinicalAmendmentsByNoteQueryHandler(IClinicalService clinicalService)
        {
            _clinicalService = clinicalService;
        }

        public async Task<ClinicalAmendmentListResponse> Handle(GetClinicalAmendmentsByNoteQuery request, CancellationToken cancellationToken)
        {
            return await _clinicalService.GetClinicalAmendmentsByNoteAsync(request.ClinicalNoteId, request.Status, request.PageNumber, request.PageSize);
        }
    }
}
