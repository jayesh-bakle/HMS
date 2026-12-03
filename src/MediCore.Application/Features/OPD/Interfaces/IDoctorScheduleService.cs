using MediCore.Application.Features.OPD.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.OPD.Interfaces
{
    public interface IDoctorScheduleService
    {
        Task<bool> CreateScheduleAsync(string doctorId, DateTime date, TimeSpan startTime, TimeSpan endTime, int slotDuration);
        Task<bool> UpdateScheduleAsync(string scheduleId, TimeSpan? startTime, TimeSpan? endTime, int? slotDuration, bool isActive);
        Task<bool> DeleteScheduleAsync(string scheduleId);
        Task<bool> BlockTimeSlotAsync(string scheduleId, TimeSpan startTime, TimeSpan endTime, string reason);
        Task<bool> UnblockTimeSlotAsync(string scheduleId, TimeSpan startTime, TimeSpan endTime);
        Task<DoctorScheduleResponse> GetScheduleAsync(string doctorId, DateTime date);
        Task<DoctorScheduleResponse> GetAvailabilityAsync(string doctorId, DateTime dateFrom, DateTime dateTo);
        Task<List<DoctorScheduleResponse>> GetSchedulesByDoctorAsync(string doctorId, DateTime dateFrom, DateTime dateTo);
        Task<bool> IsTimeSlotAvailableAsync(string doctorId, DateTime date, TimeSpan startTime, TimeSpan endTime);
    }
}
