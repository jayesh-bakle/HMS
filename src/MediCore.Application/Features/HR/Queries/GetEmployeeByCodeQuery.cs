using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Queries
{
    public class GetEmployeeByCodeQuery : IRequest<EmployeeResponse>
    {
        public string EmployeeCode { get; set; } = string.Empty;
    }
}
