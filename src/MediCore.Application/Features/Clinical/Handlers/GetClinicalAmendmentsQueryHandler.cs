using MediatR;
using MediCore.Application.Features.Clinical.Queries;
using MediCore.Application.Features.Clinical.DTOs;
using MediCore.Application.Features.Clinical.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Handlers
{
    public class GetClinicalAmendmentsQueryHandler : IRequestHandler<GetClinicalAmendmentsQuery, ClinicalAmendmentListResponse>
    {
        private readonly IClinicalService _clinicalService;

        public GetClinicalAmendmentsQueryHandler(IClinicalService clinicalService)
        {
            _clinicalService = clinicalService;
        }

        public async Task<ClinicalAmendmentListResponse> Handle(GetClinicalAmendmentsQuery request, CancellationToken cancellationToken)
        {
            return await _clinicalService.GetClinicalAmendmentsAsync(request.ClinicalNoteId, request.Status, request.PageNumber, request.PageSize);
        }
    }
}
