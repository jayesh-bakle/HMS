using MediatR;
using MediCore.Application.Features.IPD.Queries;
using MediCore.Application.Features.IPD.DTOs;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class GetAdmissionsByPatientQueryHandler : IRequestHandler<GetAdmissionsByPatientQuery, AdmissionListResponse>
    {
        private readonly IAdmissionService _admissionService;

        public GetAdmissionsByPatientQueryHandler(IAdmissionService admissionService)
        {
            _admissionService = admissionService;
        }

        public async Task<AdmissionListResponse> Handle(GetAdmissionsByPatientQuery request, CancellationToken cancellationToken)
        {
            return await _admissionService.GetAdmissionsByPatientAsync(request.PatientId, request.AdmissionDateFrom, request.AdmissionDateTo, request.Status);
        }
    }
}
