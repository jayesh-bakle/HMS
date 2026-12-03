using MediatR;
using MediCore.Application.Features.PatientRegistration.Commands;
using MediCore.Application.Features.PatientRegistration.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.PatientRegistration.Handlers
{
    public class DeletePatientCommandHandler : IRequestHandler<DeletePatientCommand, bool>
    {
        private readonly IPatientService _patientService;

        public DeletePatientCommandHandler(IPatientService patientService)
        {
            _patientService = patientService;
        }

        public async Task<bool> Handle(DeletePatientCommand request, CancellationToken cancellationToken)
        {
            return await _patientService.DeletePatientAsync(request.PatientId);
        }
    }
}
