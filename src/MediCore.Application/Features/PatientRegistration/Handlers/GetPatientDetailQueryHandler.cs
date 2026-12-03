using MediatR;
using MediCore.Application.Features.PatientRegistration.Queries;
using MediCore.Application.Features.PatientRegistration.DTOs;
using MediCore.Application.Features.PatientRegistration.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.PatientRegistration.Handlers
{
    public class GetPatientDetailQueryHandler : IRequestHandler<GetPatientDetailQuery, PatientDetailResponse>
    {
        private readonly IPatientService _patientService;

        public GetPatientDetailQueryHandler(IPatientService patientService)
        {
            _patientService = patientService;
        }

        public async Task<PatientDetailResponse> Handle(GetPatientDetailQuery request, CancellationToken cancellationToken)
        {
            return await _patientService.GetPatientDetailAsync(request.PatientId);
        }
    }
}
