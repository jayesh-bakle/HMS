using MediatR;
using MediCore.Application.Features.IPD.Commands;
using MediCore.Application.Features.IPD.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Handlers
{
    public class TransferPatientCommandHandler : IRequestHandler<TransferPatientCommand, bool>
    {
        private readonly IAdmissionService _admissionService;

        public TransferPatientCommandHandler(IAdmissionService admissionService)
        {
            _admissionService = admissionService;
        }

        public async Task<bool> Handle(TransferPatientCommand request, CancellationToken cancellationToken)
        {
            return await _admissionService.TransferPatientAsync(request.AdmissionId, request.FromWardId, request.ToWardId, request.Reason);
        }
    }
}
