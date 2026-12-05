using MediCore.Application.Features.Laboratory.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Interfaces
{
    public interface ILabOrderService
    {
        Task<LabOrderResponse> CreateLabOrderAsync(CreateLabOrderRequest request);
        Task<LabOrderResponse?> GetLabOrderByIdAsync(string id);
        Task<bool> DeleteLabOrderAsync(string id);
        Task<LabOrderListResponse> GetLabOrdersAsync(string? status = null, int pageNumber = 1, int pageSize = 20);
    }
}
