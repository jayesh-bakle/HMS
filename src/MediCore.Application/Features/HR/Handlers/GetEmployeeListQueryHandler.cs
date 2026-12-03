using MediatR;
using MediCore.Application.Features.HR.Queries;
using MediCore.Application.Features.HR.DTOs;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class GetEmployeeListQueryHandler : IRequestHandler<GetEmployeeListQuery, EmployeeListResponse>
    {
        private readonly IEmployeeService _employeeService;

        public GetEmployeeListQueryHandler(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task<EmployeeListResponse> Handle(GetEmployeeListQuery request, CancellationToken cancellationToken)
        {
            return await _employeeService.GetEmployeeListAsync(request);
        }
    }
}
