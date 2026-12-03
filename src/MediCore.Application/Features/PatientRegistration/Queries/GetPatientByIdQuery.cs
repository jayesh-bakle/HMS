using MediatR;
using MediCore.Application.Features.PatientRegistration.DTOs;

namespace MediCore.Application.Features.PatientRegistration.Queries
{
    public class GetPatientByIdQuery : IRequest<PatientResponse>
    {
        public string PatientId { get; set; } = string.Empty;
    }
}
