using MediatR;
using MediCore.Application.Features.HR.Commands;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class ProcessPayrollCommandHandler : IRequestHandler<ProcessPayrollCommand, bool>
    {
        private readonly IPayrollService _payrollService;

        public ProcessPayrollCommandHandler(IPayrollService payrollService)
        {
            _payrollService = payrollService;
        }

        public async Task<bool> Handle(ProcessPayrollCommand request, CancellationToken cancellationToken)
        {
            return await _payrollService.ProcessPayrollAsync(request.PayrollId);
        }
    }
}
