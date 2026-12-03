using MediatR;

namespace MediCore.Application.Features.PatientRegistration.Commands
{
    public class DeletePatientCommand : IRequest<bool>
    {
        public string PatientId { get; set; } = string.Empty;
    }
}
