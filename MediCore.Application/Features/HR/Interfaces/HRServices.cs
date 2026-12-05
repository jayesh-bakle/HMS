using MediCore.Application.Features.HR.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Interfaces
{
    public interface IDoctorService
    {
        Task<DoctorResponse> CreateDoctorAsync(CreateDoctorRequest request);
        Task<DoctorResponse?> GetDoctorByIdAsync(string id);
        Task<DoctorResponse?> UpdateDoctorAsync(string id, UpdateDoctorRequest request);
        Task<bool> DeleteDoctorAsync(string id);
        Task<DoctorListResponse> GetDoctorsAsync(string? specialization = null, int pageNumber = 1, int pageSize = 20);
    }
    public interface IEmployeeService
    {
        Task<EmployeeResponse> CreateEmployeeAsync(CreateEmployeeRequest request);
        Task<EmployeeResponse?> GetEmployeeByIdAsync(string id);
        Task<EmployeeResponse?> UpdateEmployeeAsync(string id, UpdateEmployeeRequest request);
        Task<bool> DeleteEmployeeAsync(string id);
        Task<EmployeeListResponse> GetEmployeesAsync(int pageNumber = 1, int pageSize = 20);
    }
}
