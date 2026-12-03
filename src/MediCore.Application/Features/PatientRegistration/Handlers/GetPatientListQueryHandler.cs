using MediatR;
using MediCore.Application.Features.PatientRegistration.Queries;
using MediCore.Application.Features.PatientRegistration.DTOs;
using MediCore.Application.Features.PatientRegistration.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.PatientRegistration.Handlers
{
    public class GetPatientListQueryHandler : IRequestHandler<GetPatientListQuery, PatientListResponse>
    {
        private readonly IPatientService _patientService;

        public GetPatientListQueryHandler(IPatientService patientService)
        {
            _patientService = patientService;
        }

        public async Task<PatientListResponse> Handle(GetPatientListQuery request, CancellationToken cancellationToken)
        {
            return await _patientService.GetPatientListAsync(request);
        }
    }
}
