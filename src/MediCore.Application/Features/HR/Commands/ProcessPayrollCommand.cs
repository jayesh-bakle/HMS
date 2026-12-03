using MediatR;

namespace MediCore.Application.Features.HR.Commands
{
    public class ProcessPayrollCommand : IRequest<bool>
    {
        public string PayrollId { get; set; } = string.Empty;
    }
}
