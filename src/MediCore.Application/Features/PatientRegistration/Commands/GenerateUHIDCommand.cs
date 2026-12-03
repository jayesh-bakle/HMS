using MediatR;

namespace MediCore.Application.Features.PatientRegistration.Commands
{
    public class GenerateUHIDCommand : IRequest<string>
    {
        public string HospitalId { get; set; } = string.Empty;
    }
}
