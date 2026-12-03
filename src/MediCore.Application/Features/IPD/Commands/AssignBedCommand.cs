using MediatR;
using MediCore.Application.Features.IPD.DTOs;

namespace MediCore.Application.Features.IPD.Commands
{
    public class AssignBedCommand : IRequest<bool>
    {
        public string BedId { get; set; } = string.Empty;
        public string AdmissionId { get; set; } = string.Empty;
    }
}
