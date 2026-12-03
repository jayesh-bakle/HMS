using MediatR;
using MediCore.Application.Features.Clinical.Queries;
using MediCore.Application.Features.Clinical.DTOs;
using MediCore.Application.Features.Clinical.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Handlers
{
    public class GetPrescriptionByIdQueryHandler : IRequestHandler<GetPrescriptionByIdQuery, PrescriptionResponse>
    {
        private readonly IClinicalService _clinicalService;

        public GetPrescriptionByIdQueryHandler(IClinicalService clinicalService)
        {
            _clinicalService = clinicalService;
        }

        public async Task<PrescriptionResponse> Handle(GetPrescriptionByIdQuery request, CancellationToken cancellationToken)
        {
            return await _clinicalService.GetPrescriptionByIdAsync(request.PrescriptionId);
        }
    }
}
