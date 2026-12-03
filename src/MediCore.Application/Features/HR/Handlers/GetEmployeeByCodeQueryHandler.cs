using MediatR;
using MediCore.Application.Features.HR.Queries;
using MediCore.Application.Features.HR.DTOs;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class GetEmployeeByCodeQueryHandler : IRequestHandler<GetEmployeeByCodeQuery, EmployeeResponse>
    {
        private readonly IEmployeeService _employeeService;

        public GetEmployeeByCodeQueryHandler(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task<EmployeeResponse> Handle(GetEmployeeByCodeQuery request, CancellationToken cancellationToken)
        {
            return await _employeeService.GetEmployeeByCodeAsync(request.EmployeeCode);
        }
    }
}
