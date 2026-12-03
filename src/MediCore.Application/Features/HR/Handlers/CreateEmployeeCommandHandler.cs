using MediatR;
using MediCore.Application.Features.HR.Commands;
using MediCore.Application.Features.HR.DTOs;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, string>
    {
        private readonly IEmployeeService _employeeService;

        public CreateEmployeeCommandHandler(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task<string> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreateEmployeeRequest
            {
                EmployeeCode = request.EmployeeCode,
                FirstName = request.FirstName,
                LastName = request.LastName,
                MiddleName = request.MiddleName,
                Email = request.Email,
                Phone = request.Phone,
                DepartmentId = request.DepartmentId,
                Designation = request.Designation,
                JoiningDate = request.JoiningDate,
                Salary = request.Salary,
                BankAccountNumber = request.BankAccountNumber,
                BankIFSC = request.BankIFSC,
                PAN = request.PAN,
                Aadhaar = request.Aadhaar,
                Address = request.Address,
                EmergencyContactName = request.EmergencyContactName,
                EmergencyContactPhone = request.EmergencyContactPhone,
                BloodGroup = request.BloodGroup,
                Nationality = request.Nationality
            };

            return await _employeeService.CreateEmployeeAsync(requestDto);
        }
    }
}
