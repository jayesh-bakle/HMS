using MediatR;
using MediCore.Application.Features.IPD.Queries;
using MediCore.Application.Features.IPD.DTOs;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class GetAdmissionsByWardQueryHandler : IRequestHandler<GetAdmissionsByWardQuery, AdmissionListResponse>
    {
        private readonly IAdmissionService _admissionService;

        public GetAdmissionsByWardQueryHandler(IAdmissionService admissionService)
        {
            _admissionService = admissionService;
        }

        public async Task<AdmissionListResponse> Handle(GetAdmissionsByWardQuery request, CancellationToken cancellationToken)
        {
            return await _admissionService.GetAdmissionsByWardAsync(request.WardId, request.AdmissionDateFrom, request.AdmissionDateTo, request.Status);
        }
    }
}
