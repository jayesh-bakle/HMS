using MediatR;
using MediCore.Application.Features.IPD.Queries;
using MediCore.Application.Features.IPD.DTOs;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class GetAdmissionsByDoctorQueryHandler : IRequestHandler<GetAdmissionsByDoctorQuery, AdmissionListResponse>
    {
        private readonly IAdmissionService _admissionService;

        public GetAdmissionsByDoctorQueryHandler(IAdmissionService admissionService)
        {
            _admissionService = admissionService;
        }

        public async Task<AdmissionListResponse> Handle(GetAdmissionsByDoctorQuery request, CancellationToken cancellationToken)
        {
            return await _admissionService.GetAdmissionsByDoctorAsync(request.DoctorId, request.AdmissionDateFrom, request.AdmissionDateTo, request.Status);
        }
    }
}
