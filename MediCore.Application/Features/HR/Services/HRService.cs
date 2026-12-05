using MediCore.Application.Common.Interfaces;
using MediCore.Application.Features.HR.DTOs;
using MediCore.Application.Features.HR.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Application.Features.HR.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IApplicationDbContext _context;
        public DoctorService(IApplicationDbContext context) { _context = context; }

        public async Task<DoctorResponse> CreateDoctorAsync(CreateDoctorRequest request)
        {
            var doctor = new Doctor
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Specialization = request.Specialization,
                Qualification = request.Qualification,
                Gender = request.Gender,
                ContactNumber = request.ContactNumber,
                Email = request.Email,
                HospitalId = Guid.Parse(request.HospitalId),
                DepartmentId = Guid.Parse(request.DepartmentId ?? "00000000-0000-0000-0000-000000000000"),
                LicenseNumber = request.LicenseNumber,
                ExperienceYears = request.ExperienceYears,
                ConsultationFee = request.ConsultationFee,
                Status = "Active",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.NewGuid()
            };
            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();
            return MapToResponse(doctor);
        }

        public async Task<DoctorResponse?> GetDoctorByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var d = await _context.Doctors.Include(d => d.Hospital).Include(d => d.Department).FirstOrDefaultAsync(d => d.Id == guid);
            if (d == null) return null;
            return MapToResponse(d);
        }

        public async Task<DoctorResponse?> UpdateDoctorAsync(string id, UpdateDoctorRequest request)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var d = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == guid);
            if (d == null) return null;
            d.FirstName = request.FirstName;
            d.LastName = request.LastName;
            d.Specialization = request.Specialization;
            d.Qualification = request.Qualification;
            d.Gender = request.Gender;
            d.ContactNumber = request.ContactNumber;
            d.Email = request.Email;
            d.DepartmentId = Guid.Parse(request.DepartmentId ?? "00000000-0000-0000-0000-000000000000");
            d.LicenseNumber = request.LicenseNumber;
            d.ExperienceYears = request.ExperienceYears;
            d.ConsultationFee = request.ConsultationFee;
            d.Status = request.Status;
            await _context.SaveChangesAsync();
            return await GetDoctorByIdAsync(id);
        }

        public async Task<bool> DeleteDoctorAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return false;
            var d = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == guid);
            if (d == null) return false;
            _context.Doctors.Remove(d);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<DoctorListResponse> GetDoctorsAsync(string? specialization = null, int pageNumber = 1, int pageSize = 20)
        {
            var query = _context.Doctors.Include(d => d.Hospital).Include(d => d.Department).AsQueryable();
            if (!string.IsNullOrWhiteSpace(specialization))
                query = query.Where(d => d.Specialization == specialization);
            var total = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return new DoctorListResponse
            {
                Doctors = items.Select(MapToResponse).ToList(),
                TotalCount = total
            };
        }

        private static DoctorResponse MapToResponse(Doctor d)
        {
            return new DoctorResponse
            {
                Id = d.Id.ToString(),
                FirstName = d.FirstName,
                LastName = d.LastName,
                Specialization = d.Specialization,
                Qualification = d.Qualification,
                Gender = d.Gender,
                ContactNumber = d.ContactNumber,
                Email = d.Email,
                HospitalId = d.HospitalId.ToString(),
                HospitalName = d.Hospital != null ? d.Hospital.Name : string.Empty,
                DepartmentId = d.DepartmentId.ToString(),
                DepartmentName = d.Department != null ? d.Department.Name : string.Empty,
                LicenseNumber = d.LicenseNumber,
                ExperienceYears = d.ExperienceYears,
                ConsultationFee = d.ConsultationFee,
                Status = d.Status,
                CreatedAt = d.CreatedAt
            };
        }
    }

    public class EmployeeService : IEmployeeService
    {
        private readonly IApplicationDbContext _context;
        public EmployeeService(IApplicationDbContext context) { _context = context; }

        public async Task<EmployeeResponse> CreateEmployeeAsync(CreateEmployeeRequest request)
        {
            var emp = new Employee
            {
                EmployeeCode = request.EmployeeCode,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Phone = request.Phone,
                DepartmentId = string.IsNullOrWhiteSpace(request.DepartmentId) ? null : Guid.Parse(request.DepartmentId),
                Designation = request.Designation,
                JoiningDate = request.JoiningDate,
                Salary = request.Salary,
                Status = "Active",
                CreatedAt = DateTime.UtcNow
            };
            _context.Employees.Add(emp);
            await _context.SaveChangesAsync();
            return MapToResponse(emp);
        }

        public async Task<EmployeeResponse?> GetEmployeeByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var e = await _context.Employees.Include(e => e.Department).FirstOrDefaultAsync(e => e.Id == guid);
            if (e == null) return null;
            return MapToResponse(e);
        }

        public async Task<EmployeeResponse?> UpdateEmployeeAsync(string id, UpdateEmployeeRequest request)
        {
            if (!Guid.TryParse(id, out var guid)) return null;
            var e = await _context.Employees.FirstOrDefaultAsync(e => e.Id == guid);
            if (e == null) return null;
            e.FirstName = request.FirstName;
            e.LastName = request.LastName;
            e.Email = request.Email;
            e.Phone = request.Phone;
            e.DepartmentId = string.IsNullOrWhiteSpace(request.DepartmentId) ? null : Guid.Parse(request.DepartmentId);
            e.Designation = request.Designation;
            e.JoiningDate = request.JoiningDate;
            e.Salary = request.Salary;
            e.Status = request.Status;
            await _context.SaveChangesAsync();
            return await GetEmployeeByIdAsync(id);
        }

        public async Task<bool> DeleteEmployeeAsync(string id)
        {
            if (!Guid.TryParse(id, out var guid)) return false;
            var e = await _context.Employees.FirstOrDefaultAsync(e => e.Id == guid);
            if (e == null) return false;
            _context.Employees.Remove(e);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<EmployeeListResponse> GetEmployeesAsync(int pageNumber = 1, int pageSize = 20)
        {
            var query = _context.Employees.Include(e => e.Department).AsQueryable();
            var total = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return new EmployeeListResponse
            {
                Employees = items.Select(MapToResponse).ToList(),
                TotalCount = total
            };
        }

        private static EmployeeResponse MapToResponse(Employee e)
        {
            return new EmployeeResponse
            {
                Id = e.Id.ToString(),
                EmployeeCode = e.EmployeeCode,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Phone = e.Phone,
                DepartmentId = e.DepartmentId?.ToString(),
                DepartmentName = e.Department != null ? e.Department.Name : string.Empty,
                Designation = e.Designation,
                JoiningDate = e.JoiningDate,
                Salary = e.Salary,
                Status = e.Status,
                CreatedAt = e.CreatedAt
            };
        }
    }
}
