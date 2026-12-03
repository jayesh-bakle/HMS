using MediatR;

namespace MediCore.Application.Features.Radiology.Commands
{
    public class DeleteRadiologyResultCommand : IRequest<bool>
    {
        public string RadiologyResultId { get; set; } = string.Empty;
    }
}
