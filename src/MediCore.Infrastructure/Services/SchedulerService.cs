using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Services
{
    public class SchedulerService : ISchedulerService
    {
        private readonly IApplicationDbContext _context;

        public SchedulerService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateScheduleAsync(CreateScheduleRequest request)
        {
            var schedule = new Schedule
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Recurrence = request.Recurrence,
                RecurrencePattern = request.RecurrencePattern,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                ResourceId = request.ResourceId,
                ResourceType = request.ResourceType,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty,
                Status = "Active"
            };

            _context.Schedules.Add(schedule);
            await _context.SaveChangesAsync();

            return schedule.Id.ToString();
        }

        public async Task<bool> UpdateScheduleAsync(UpdateScheduleRequest request)
        {
            if (!Guid.TryParse(request.ScheduleId, out var scheduleGuid))
                return false;

            var schedule = await _context.Schedules.FindAsync(Guid.Parse(request.ScheduleId));
            if (schedule == null)
                return false;

            if (!string.IsNullOrEmpty(request.Name))
                schedule.Name = request.Name;

            if (request.StartDate.HasValue)
                schedule.StartDate = request.StartDate.Value;

            if (request.EndDate.HasValue)
                schedule.EndDate = request.EndDate.Value;

            if (!string.IsNullOrEmpty(request.Recurrence))
                schedule.Recurrence = request.Recurrence;

            if (!string.IsNullOrEmpty(request.RecurrencePattern))
                schedule.RecurrencePattern = request.RecurrencePattern;

            if (request.StartTime.HasValue)
                schedule.StartTime = request.StartTime.Value;

            if (request.EndTime.HasValue)
                schedule.EndTime = request.EndTime.Value;

            if (request.ResourceId.HasValue)
                schedule.ResourceId = request.ResourceId.Value;

            if (!string.IsNullOrEmpty(request.ResourceType))
                schedule.ResourceType = request.ResourceType;

            if (request.Status.HasValue)
                schedule.Status = request.Status.Value;

            schedule.UpdatedAt = DateTime.UtcNow;
            schedule.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteScheduleAsync(string scheduleId)
        {
            if (!Guid.TryParse(scheduleId, out var scheduleGuid))
                return false;

            var schedule = await _context.Schedules.FindAsync(Guid.Parse(scheduleId));
            if (schedule == null)
                return false;

            schedule.Status = "Cancelled";
            schedule.UpdatedAt = DateTime.UtcNow;
            schedule.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ScheduleResponse> GetScheduleByIdAsync(string scheduleId)
        {
            if (!Guid.TryParse(scheduleId, out var scheduleGuid))
                return null;

            var schedule = await _context.Schedules.FindAsync(Guid.Parse(scheduleId));
            if (schedule == null)
                return null;

            return MapToScheduleResponse(schedule);
        }

        public async Task<ScheduleListResponse> GetScheduleListAsync(ScheduleSearchRequest request)
        {
            var query = _context.Schedules.AsQueryable();

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(s => s.Name.Contains(request.SearchTerm));

            if (request.ResourceId.HasValue)
                query = query.Where(s => s.ResourceId == request.ResourceId.Value);

            if (!string.IsNullOrEmpty(request.ResourceType))
                query = query.Where(s => s.ResourceType == request.ResourceType);

            if (request.Status.HasValue)
                query = query.Where(s => s.Status == request.Status.Value);

            if (request.DateFrom.HasValue)
                query = query.Where(s => s.StartDate >= request.DateFrom.Value);

            if (request.DateTo.HasValue)
                query = query.Where(s => s.StartDate <= request.DateTo.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var schedules = await query
                .OrderByDescending(s => s.StartDate)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(s => MapToScheduleResponse(s))
                .ToListAsync();

            return new ScheduleListResponse
            {
                Schedules = schedules,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<bool> IsTimeSlotAvailableAsync(string resourceId, DateTime startTime, DateTime endTime)
        {
            if (!Guid.TryParse(resourceId, out var resourceGuid))
                return false;

            var conflictingSchedule = await _context.Schedules
                .AnyAsync(s => s.ResourceId == Guid.Parse(resourceId) &&
                               s.StartTime < endTime &&
                               s.StartTime < endTime &&
                               s.Status == "Active");

            return !conflictingSchedule;
        }

        private ScheduleResponse MapToScheduleResponse(Schedule schedule)
        {
            return new ScheduleResponse
            {
                Id = schedule.Id.ToString(),
                Name = schedule.Name,
                StartDate = schedule.StartDate,
                EndDate = schedule.EndDate,
                Recurrence = schedule.Recurrence,
                RecurrencePattern = schedule.RecurrencePattern,
                StartTime = schedule.StartTime,
                EndTime = schedule.EndTime,
                ResourceId = schedule.ResourceId.ToString(),
                ResourceType = schedule.ResourceType,
                Status = schedule.Status,
                CreatedAt = schedule.CreatedAt,
                CreatedBy = schedule.CreatedBy.ToString()
            };
        }
    }
}
