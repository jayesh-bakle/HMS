using MediatR;
using MediCore.Application.Features.IPD.DTOs;

namespace MediCore.Application.Features.IPD.Commands
{
    public class TransferPatientCommand : IRequest<bool>
    {
        public string AdmissionId { get; set; } = string.Empty;
        public string FromWardId { get; set; } = string.Empty;
        public string ToWardId { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }
}
