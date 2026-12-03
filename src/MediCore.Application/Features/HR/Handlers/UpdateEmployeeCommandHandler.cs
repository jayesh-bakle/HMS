using MediatR;
using MediCore.Application.Features.HR.Commands;
using MediCore.Application.Features.HR.DTOs;
using MediCore.Application.Features.HR.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Handlers
{
    public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, bool>
    {
        private readonly IEmployeeService _employeeService;

        public UpdateEmployeeCommandHandler(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task<bool> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new UpdateEmployeeRequest
            {
                EmployeeId = request.EmployeeId,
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
                Nationality = request.Nationality,
                IsActive = request.IsActive
            };

            return await _employeeService.UpdateEmployeeAsync(requestDto);
        }
    }
}
