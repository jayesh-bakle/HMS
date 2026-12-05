using MediCore.Application.Features.OPD.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Interfaces
{
    public interface IAppointmentService
    {
        Task<AppointmentResponse> CreateAppointmentAsync(CreateAppointmentRequest request);
        Task<AppointmentResponse?> GetAppointmentByIdAsync(string id);
        Task<AppointmentResponse?> UpdateAppointmentAsync(string id, UpdateAppointmentRequest request);
        Task<bool> DeleteAppointmentAsync(string id);
        Task<AppointmentListResponse> GetAppointmentsAsync(AppointmentSearchRequest request);
    }
}
