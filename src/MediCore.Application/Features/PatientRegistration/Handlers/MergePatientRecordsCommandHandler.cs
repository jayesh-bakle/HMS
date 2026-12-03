using MediatR;
using MediCore.Application.Features.PatientRegistration.Commands;
using MediCore.Application.Features.PatientRegistration.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.PatientRegistration.Handlers
{
    public class MergePatientRecordsCommandHandler : IRequestHandler<MergePatientRecordsCommand, bool>
    {
        private readonly IPatientService _patientService;

        public MergePatientRecordsCommandHandler(IPatientService patientService)
        {
            _patientService = patientService;
        }

        public async Task<bool> Handle(MergePatientRecordsCommand request, CancellationToken cancellationToken)
        {
            return await _patientService.MergePatientRecordsAsync(request.SourcePatientId, request.TargetPatientId);
        }
    }
}
