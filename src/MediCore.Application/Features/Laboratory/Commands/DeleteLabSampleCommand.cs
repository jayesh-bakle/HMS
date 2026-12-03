using MediatR;

namespace MediCore.Application.Features.Laboratory.Commands
{
    public class DeleteLabSampleCommand : IRequest<bool>
    {
        public string LabSampleId { get; set; } = string.Empty;
    }
}
