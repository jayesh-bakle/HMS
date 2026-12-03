using MediatR;

namespace MediCore.Application.Features.Radiology.Commands
{
    public class DeleteRadiologyTestCommand : IRequest<bool>
    {
        public string RadiologyTestId { get; set; } = string.Empty;
    }
}
