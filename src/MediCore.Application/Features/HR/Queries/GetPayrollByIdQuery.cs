using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Queries
{
    public class GetPayrollByIdQuery : IRequest<PayrollResponse>
    {
        public string PayrollId { get; set; } = string.Empty;
    }
}
