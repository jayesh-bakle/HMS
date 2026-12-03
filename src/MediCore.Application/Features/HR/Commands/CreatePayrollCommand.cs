using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Commands
{
    public class CreatePayrollCommand : IRequest<string>
    {
        public string EmployeeId { get; set; } = string.Empty;
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal HRA { get; set; } = 0;
        public decimal DA { get; set; } = 0;
        public decimal TA { get; set; } = 0;
        public decimal MA { get; set; } = 0;
        public decimal OtherAllowances { get; set; } = 0;
        public decimal GrossSalary { get; set; }
        public decimal PF { get; set; } = 0;
        public decimal ESI { get; set; } = 0;
        public decimal PT { get; set; } = 0;
        public decimal TDS { get; set; } = 0;
        public decimal OtherDeductions { get; set; } = 0;
        public decimal TotalDeductions { get; set; }
        public decimal NetSalary { get; set; }
    }
}
