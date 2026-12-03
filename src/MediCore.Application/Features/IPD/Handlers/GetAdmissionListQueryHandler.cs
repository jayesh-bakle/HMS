using MediatR;
using MediCore.Application.Features.IPD.Queries;
using MediCore.Application.Features.IPD.DTOs;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class GetAdmissionListQueryHandler : IRequestHandler<GetAdmissionListQuery, AdmissionListResponse>
    {
        private readonly IAdmissionService _admissionService;

        public GetAdmissionListQueryHandler(IAdmissionService admissionService)
        {
            _admissionService = admissionService;
        }

        public async Task<AdmissionListResponse> Handle(GetAdmissionListQuery request, CancellationToken cancellationToken)
        {
            return await _admissionService.GetAdmissionListAsync(request);
        }
    }
}
