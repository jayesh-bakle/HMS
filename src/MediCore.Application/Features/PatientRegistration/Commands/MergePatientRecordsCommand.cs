using MediatR;

namespace MediCore.Application.Features.PatientRegistration.Commands
{
    public class MergePatientRecordsCommand : IRequest<bool>
    {
        public string SourcePatientId { get; set; } = string.Empty;
        public string TargetPatientId { get; set; } = string.Empty;
    }
}
