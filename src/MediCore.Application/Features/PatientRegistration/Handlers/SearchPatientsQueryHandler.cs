using MediatR;
using MediCore.Application.Features.PatientRegistration.Queries;
using MediCore.Application.Features.PatientRegistration.DTOs;
using MediCore.Application.Features.PatientRegistration.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.PatientRegistration.Handlers
{
    public class SearchPatientsQueryHandler : IRequestHandler<SearchPatientsQuery, PatientListResponse>
    {
        private readonly IPatientService _patientService;

        public SearchPatientsQueryHandler(IPatientService patientService)
        {
            _patientService = patientService;
        }

        public async Task<PatientListResponse> Handle(SearchPatientsQuery request, CancellationToken cancellationToken)
        {
            return await _patientService.SearchPatientsAsync(request);
        }
    }
}
