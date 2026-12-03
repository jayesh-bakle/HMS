using MediCore.Application.Features.OPD.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Interfaces
{
    public interface IAppointmentService
    {
        Task<string> CreateAppointmentAsync(CreateAppointmentRequest request);
        Task<bool> UpdateAppointmentAsync(UpdateAppointmentRequest request);
        Task<bool> CancelAppointmentAsync(string appointmentId, string reason);
        Task<bool> RescheduleAppointmentAsync(string appointmentId, DateTime newAppointmentDate, string reason);
        Task<AppointmentResponse> GetAppointmentByIdAsync(string appointmentId);
        Task<AppointmentListResponse> GetAppointmentListAsync(GetAppointmentListRequest request);
        Task<AppointmentListResponse> GetAppointmentsByDoctorAsync(string doctorId, DateTime dateFrom, DateTime dateTo, string status);
        Task<AppointmentListResponse> GetAppointmentsByPatientAsync(string patientId, DateTime dateFrom, DateTime dateTo, string status);
        Task<AppointmentListResponse> GetAppointmentsByDepartmentAsync(string departmentId, DateTime dateFrom, DateTime dateTo, string status);
        Task<bool> IsTimeSlotAvailableAsync(string doctorId, DateTime appointmentDate, TimeSpan duration);
        Task<List<DateTime>> GetAvailableTimeSlotsAsync(string doctorId, DateTime date, TimeSpan slotDuration);
    }
}
