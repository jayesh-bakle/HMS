using MediatR;

namespace MediCore.Application.Features.Laboratory.Commands
{
    public class DeleteLabResultCommand : IRequest<bool>
    {
        public string LabResultId { get; set; } = string.Empty;
    }
}
