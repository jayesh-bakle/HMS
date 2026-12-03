using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Commands
{
    public class UpdateEmployeeCommand : IRequest<bool>
    {
        public string EmployeeId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string DepartmentId { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public DateTime? JoiningDate { get; set; }
        public decimal? Salary { get; set; }
        public string BankAccountNumber { get; set; } = string.Empty;
        public string BankIFSC { get; set; } = string.Empty;
        public string PAN { get; set; } = string.Empty;
        public string Aadhaar { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string EmergencyContactName { get; set; } = string.Empty;
        public string EmergencyContactPhone { get; set; } = string.Empty;
        public string BloodGroup { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
    }
}
