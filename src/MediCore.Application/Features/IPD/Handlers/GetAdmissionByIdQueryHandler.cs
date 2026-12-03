using MediatR;
using MediCore.Application.Features.IPD.Queries;
using MediCore.Application.Features.IPD.DTOs;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class GetAdmissionByIdQueryHandler : IRequestHandler<GetAdmissionByIdQuery, AdmissionResponse>
    {
        private readonly IAdmissionService _admissionService;

        public GetAdmissionByIdQueryHandler(IAdmissionService admissionService)
        {
            _admissionService = admissionService;
        }

        public async Task<AdmissionResponse> Handle(GetAdmissionByIdQuery request, CancellationToken cancellationToken)
        {
            return await _admissionService.GetAdmissionByIdAsync(request.AdmissionId);
        }
    }
}
