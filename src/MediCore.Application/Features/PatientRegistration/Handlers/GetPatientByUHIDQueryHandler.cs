using MediatR;
using MediCore.Application.Features.PatientRegistration.Queries;
using MediCore.Application.Features.PatientRegistration.DTOs;
using MediCore.Application.Features.PatientRegistration.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.PatientRegistration.Handlers
{
    public class GetPatientByUHIDQueryHandler : IRequestHandler<GetPatientByUHIDQuery, PatientResponse>
    {
        private readonly IPatientService _patientService;

        public GetPatientByUHIDQueryHandler(IPatientService patientService)
        {
            _patientService = patientService;
        }

        public async Task<PatientResponse> Handle(GetPatientByUHIDQuery request, CancellationToken cancellationToken)
        {
            return await _patientService.GetPatientByUHIDAsync(request.UHID);
        }
    }
}
