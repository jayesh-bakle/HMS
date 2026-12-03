using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Commands
{
    public class GeneratePayslipCommand : IRequest<PayslipResponse>
    {
        public string PayrollId { get; set; } = string.Empty;
    }
}
