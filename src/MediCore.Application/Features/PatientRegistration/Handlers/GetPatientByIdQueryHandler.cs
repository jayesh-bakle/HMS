using MediatR;
using MediCore.Application.Features.PatientRegistration.Queries;
using MediCore.Application.Features.PatientRegistration.DTOs;
using MediCore.Application.Features.PatientRegistration.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.PatientRegistration.Handlers
{
    public class GetPatientByIdQueryHandler : IRequestHandler<GetPatientByIdQuery, PatientResponse>
    {
        private readonly IPatientService _patientService;

        public GetPatientByIdQueryHandler(IPatientService patientService)
        {
            _patientService = patientService;
        }

        public async Task<PatientResponse> Handle(GetPatientByIdQuery request, CancellationToken cancellationToken)
        {
            return await _patientService.GetPatientByIdAsync(request.PatientId);
        }
    }
}
