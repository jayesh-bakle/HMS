using MediatR;

namespace MediCore.Application.Features.HR.Commands
{
    public class CreateLeaveTypeCommand : IRequest<string>
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int MaxDaysPerYear { get; set; }
        public bool IsCarryForward { get; set; }
        public bool RequiresApproval { get; set; } = true;
    }
}
