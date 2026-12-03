using MediatR;
using MediCore.Application.Features.PatientRegistration.DTOs;

namespace MediCore.Application.Features.PatientRegistration.Queries
{
    public class GetPatientByUHIDQuery : IRequest<PatientResponse>
    {
        public string UHID { get; set; } = string.Empty;
    }
}
