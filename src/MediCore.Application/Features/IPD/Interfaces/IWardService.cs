using MediCore.Application.Features.IPD.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.IPD.Interfaces
{
    public interface IWardService
    {
        Task<string> CreateWardAsync(string departmentId, string name, string wardType, int totalBeds, int occupiedBeds, int availableBeds, int reservedBeds, int maintenanceBeds);
        Task<bool> UpdateWardAsync(string wardId, string name, string wardType, int? totalBeds, int? occupiedBeds, int? availableBeds, int? reservedBeds, int? maintenanceBeds);
        Task<bool> DeleteWardAsync(string wardId);
        Task<WardResponse> GetWardByIdAsync(string wardId);
        Task<WardListResponse> GetWardListAsync(WardSearchRequest request);
        Task<WardListResponse> GetWardsByDepartmentAsync(string departmentId, string wardType, string status);
        Task<WardOccupancyReportResponse> GetWardOccupancyReportAsync(string departmentId, DateTime? dateFrom, DateTime? dateTo);
        Task<BedListResponse> GetBedAvailabilityAsync(string wardId, string bedType, string bedStatus);
        Task<WardOccupancyReportResponse> GetWardOccupancyReportAsync(string departmentId, DateTime? dateFrom, DateTime? dateTo);
        Task<bool> IsWardAvailableAsync(string wardId);
    }
}
