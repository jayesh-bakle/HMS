using MediatR;
using MediCore.Application.Features.PatientRegistration.Commands;
using MediCore.Application.Features.PatientRegistration.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.PatientRegistration.Handlers
{
    public class GenerateUHIDCommandHandler : IRequestHandler<GenerateUHIDCommand, string>
    {
        private readonly IPatientService _patientService;

        public GenerateUHIDCommandHandler(IPatientService patientService)
        {
            _patientService = patientService;
        }

        public async Task<string> Handle(GenerateUHIDCommand request, CancellationToken cancellationToken)
        {
            return await _patientService.GenerateUHIDAsync(request.HospitalId);
        }
    }
}
