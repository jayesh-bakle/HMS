using MediatR;
using MediCore.Application.Features.IPD.Commands;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class DischargePatientCommandHandler : IRequestHandler<DischargePatientCommand, bool>
    {
        private readonly IAdmissionService _admissionService;

        public DischargePatientCommandHandler(IAdmissionService admissionService)
        {
            _admissionService = admissionService;
        }

        public async Task<bool> Handle(DischargePatientCommand request, CancellationToken cancellationToken)
        {
            return await _admissionService.DischargePatientAsync(request.AdmissionId, request.DischargeDate, request.DischargeType, request.DischargeSummary, request.DischargeInstructions, request.DischargeCondition);
        }
    }
}
