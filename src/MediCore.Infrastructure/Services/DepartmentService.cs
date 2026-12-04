using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IApplicationDbContext _context;

        public DepartmentService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateDepartmentAsync(CreateDepartmentRequest request)
        {
            var department = new Department
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                HospitalId = request.HospitalId,
                ParentDepartmentId = request.ParentDepartmentId,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = Guid.Empty
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            return department.Id.ToString();
        }

        public async Task<bool> UpdateDepartmentAsync(UpdateDepartmentRequest request)
        {
            if (!Guid.TryParse(request.DepartmentId, out var deptGuid))
                return false;

            var department = await _context.Departments.FindAsync(Guid.Parse(request.DepartmentId));
            if (department == null)
                return false;

            if (!string.IsNullOrEmpty(request.Name))
                department.Name = request.Name;

            if (!string.IsNullOrEmpty(request.Description))
                department.Description = request.Description;

            if (request.ParentDepartmentId.HasValue)
                department.ParentDepartmentId = request.ParentDepartmentId.Value;

            if (request.IsActive.HasValue)
                department.IsActive = request.IsActive.Value;

            department.UpdatedAt = DateTime.UtcNow;
            department.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteDepartmentAsync(string departmentId)
        {
            if (!Guid.TryParse(departmentId, out var deptGuid))
                return false;

            var department = await _context.Departments.FindAsync(Guid.Parse(departmentId));
            if (department == null)
                return false;

            department.IsActive = false;
            department.UpdatedAt = DateTime.UtcNow;
            department.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<DepartmentResponse> GetDepartmentByIdAsync(string departmentId)
        {
            if (!Guid.TryParse(departmentId, out var deptGuid))
                return null;

            var department = await _context.Departments
                .Include(d => d.Hospital)
                .Include(d => d.ParentDepartment)
                .FirstOrDefaultAsync(d => d.Id == Guid.Parse(departmentId));

            if (department == null)
                return null;

            return MapToDepartmentResponse(department);
        }

        public async Task<DepartmentListResponse> GetDepartmentListAsync(DepartmentSearchRequest request)
        {
            var query = _context.Departments
                .Include(d => d.Hospital)
                .Include(d => d.ParentDepartment)
                .Where(d => d.IsActive);

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(d => d.Name.Contains(request.SearchTerm) || 
                                        d.Description.Contains(request.SearchTerm));

            if (request.HospitalId.HasValue)
                query = query.Where(d => d.HospitalId == request.HospitalId.Value);

            if (request.ParentDepartmentId.HasValue)
                query = query.Where(d => d.ParentDepartmentId == request.ParentDepartmentId.Value);

            if (request.IsActive.HasValue)
                query = query.Where(d => d.IsActive == request.IsActive.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var departments = await query
                .Include(d => d.Hospital)
                .Include(d => d.ParentDepartment)
                .OrderBy(d => d.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(d => MapToDepartmentResponse(d))
                .ToListAsync();

            return new DepartmentListResponse
            {
                Departments = departments,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<bool> IsDepartmentNameUniqueAsync(string name, string hospitalId, string? excludeDepartmentId = null)
        {
            var query = _context.Departments.Where(d => d.Name == name && d.HospitalId == Guid.Parse(hospitalId));
            
            if (!string.IsNullOrEmpty(excludeDepartmentId))
            {
                query = query.Where(d => d.Id != Guid.Parse(excludeDepartmentId));
            }

            return !await query.AnyAsync();
        }

        private DepartmentResponse MapToDepartmentResponse(Department department)
        {
            return new DepartmentResponse
            {
                Id = department.Id.ToString(),
                Name = department.Name,
                Description = department.Description,
                HospitalId = department.HospitalId.ToString(),
                HospitalName = department.Hospital?.Name ?? string.Empty,
                ParentDepartmentId = department.ParentDepartmentId?.ToString(),
                ParentDepartmentName = department.ParentDepartment?.Name ?? string.Empty,
                IsActive = department.IsActive,
                CreatedAt = department.CreatedAt,
                CreatedBy = department.CreatedBy.ToString()
            };
        }
    }
}
