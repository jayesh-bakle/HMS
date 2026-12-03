using MediatR;
using MediCore.Application.Features.Clinical.Queries;
using MediCore.Application.Features.Clinical.DTOs;
using MediCore.Application.Features.Clinical.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Handlers
{
    public class GetClinicalNoteByIdQueryHandler : IRequestHandler<GetClinicalNoteByIdQuery, ClinicalNoteResponse>
    {
        private readonly IClinicalService _clinicalService;

        public GetClinicalNoteByIdQueryHandler(IClinicalService clinicalService)
        {
            _clinicalService = clinicalService;
        }

        public async Task<ClinicalNoteResponse> Handle(GetClinicalNoteByIdQuery request, CancellationToken cancellationToken)
        {
            return await _clinicalService.GetClinicalNoteByIdAsync(request.ClinicalNoteId);
        }
    }
}
