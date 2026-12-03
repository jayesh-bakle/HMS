using MediatR;
using MediCore.Application.Features.IPD.Queries;
using MediCore.Application.Features.IPD.DTOs;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class GetDischargeSummaryQueryHandler : IRequestHandler<GetDischargeSummaryQuery, DischargeSummaryResponse>
    {
        private readonly IAdmissionService _admissionService;

        public GetDischargeSummaryQueryHandler(IAdmissionService admissionService)
        {
            _admissionService = admissionService;
        }

        public async Task<DischargeSummaryResponse> Handle(GetDischargeSummaryQuery request, CancellationToken cancellationToken)
        {
            return await _admissionService.GetDischargeSummaryAsync(request.AdmissionId);
        }
    }
}
