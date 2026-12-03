using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Commands
{
    public class UpdatePayrollCommand : IRequest<bool>
    {
        public string PayrollId { get; set; } = string.Empty;
        public decimal? BasicSalary { get; set; }
        public decimal? HRA { get; set; }
        public decimal? DA { get; set; }
        public decimal? TA { get; set; }
        public decimal? MA { get; set; }
        public decimal? OtherAllowances { get; set; }
        public decimal? GrossSalary { get; set; }
        public decimal? PF { get; set; }
        public decimal? ESI { get; set; }
        public decimal? PT { get; set; }
        public decimal? TDS { get; set; }
        public decimal? OtherDeductions { get; set; }
        public decimal? TotalDeductions { get; set; }
        public decimal? NetSalary { get; set; }
    }
}
