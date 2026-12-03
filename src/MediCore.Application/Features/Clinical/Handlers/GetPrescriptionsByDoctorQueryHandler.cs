using MediatR;
using MediCore.Application.Features.Clinical.Queries;
using MediCore.Application.Features.Clinical.DTOs;
using MediCore.Application.Features.Clinical.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Handlers
{
    public class GetPrescriptionsByDoctorQueryHandler : IRequestHandler<GetPrescriptionsByDoctorQuery, PrescriptionListResponse>
    {
        private readonly IClinicalService _clinicalService;

        public GetPrescriptionsByDoctorQueryHandler(IClinicalService clinicalService)
        {
            _clinicalService = clinicalService;
        }

        public async Task<PrescriptionListResponse> Handle(GetPrescriptionsByDoctorQuery request, CancellationToken cancellationToken)
        {
            return await _clinicalService.GetPrescriptionsByDoctorAsync(request.DoctorId, request.DateFrom, request.DateTo, request.Status, request.PageNumber, request.PageSize, request.SortBy, request.SortOrder);
        }
    }
}
