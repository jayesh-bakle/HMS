using MediatR;

namespace MediCore.Application.Features.HR.Commands
{
    public class DeleteEmployeeCommand : IRequest<bool>
    {
        public string EmployeeId { get; set; } = string.Empty;
    }
}
