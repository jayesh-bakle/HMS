using MediatR;

namespace MediCore.Application.Features.Laboratory.Commands
{
    public class DeleteLabTestCommand : IRequest<bool>
    {
        public string LabTestId { get; set; } = string.Empty;
    }
}
