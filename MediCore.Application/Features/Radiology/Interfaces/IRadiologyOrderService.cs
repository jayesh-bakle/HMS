using MediCore.Application.Features.Radiology.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Radiology.Interfaces
{
    public interface IRadiologyOrderService
    {
        Task<RadiologyOrderResponse> CreateRadiologyOrderAsync(CreateRadiologyOrderRequest request);
        Task<RadiologyOrderResponse?> GetRadiologyOrderByIdAsync(string id);
        Task<bool> DeleteRadiologyOrderAsync(string id);
        Task<RadiologyOrderListResponse> GetRadiologyOrdersAsync(string? status = null, int pageNumber = 1, int pageSize = 20);
    }
}
