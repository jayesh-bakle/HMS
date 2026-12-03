using MediatR;
using MediCore.Application.Features.HR.Commands;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class DeleteEmployeeCommandHandler : IRequestHandler<DeleteEmployeeCommand, bool>
    {
        private readonly IEmployeeService _employeeService;

        public DeleteEmployeeCommandHandler(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            return await _employeeService.DeleteEmployeeAsync(request.EmployeeId);
        }
    }
}
