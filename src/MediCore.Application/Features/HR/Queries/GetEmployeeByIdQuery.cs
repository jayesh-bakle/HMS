using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Queries
{
    public class GetEmployeeByIdQuery : IRequest<EmployeeResponse>
    {
        public string EmployeeId { get; set; } = string.Empty;
    }
}
