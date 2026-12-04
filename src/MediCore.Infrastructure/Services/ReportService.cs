using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Services
{
    public class ReportService : IReportService
    {
        private readonly IApplicationDbContext _context;

        public ReportService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ReportItem> GenerateReportAsync(GenerateReportRequest request)
        {
            var report = new Report
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                ReportType = request.ReportType,
                Parameters = request.Parameters,
                Format = request.Format,
                Status = "Generating",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty
            };

            _context.Reports.Add(report);
            await _context.SaveChangesAsync();

            // TODO: Generate report in background
            report.Status = "Ready";
            report.GeneratedAt = DateTime.UtcNow;
            report.FilePath = $"/reports/{report.Id}.pdf";
            
            await _context.SaveChangesAsync();

            return report;
        }

        public async Task<ReportItem> GetReportByIdAsync(string reportId)
        {
            if (!Guid.TryParse(reportId, out var reportGuid))
                return null;

            var report = await _context.Reports.FindAsync(Guid.Parse(reportId));
            if (report == null)
                return null;

            return MapToReportItem(report);
        }

        public async Task<List<ReportItem>> GetReportsAsync(ReportSearchRequest request)
        {
            var query = _context.Reports.AsQueryable();

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(r => r.Title.Contains(request.SearchTerm));

            if (!string.IsNullOrEmpty(request.ReportType))
                query = query.Where(r => r.ReportType == request.ReportType);

            if (!string.IsNullOrEmpty(request.Status))
                query = query.Where(r => r.Status == request.Status);

            if (request.DateFrom.HasValue)
                query = query.Where(r => r.CreatedAt >= request.DateFrom.Value);

            if (request.DateTo.HasValue)
                query = query.Where(r => r.CreatedAt <= request.DateTo.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var reports = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(r => MapToReportItem(r))
                .ToListAsync();

            return reports;
        }

        public async Task<byte[]> ExportReportAsync(string reportId, string format)
        {
            if (!Guid.TryParse(reportId, out var reportGuid))
                return null;

            var report = await _context.Reports.FindAsync(Guid.Parse(reportId));
            if (report == null)
                return null;

            // TODO: Generate report in requested format
            return new byte[0];
        }

        public async Task<bool> ScheduleReportAsync(ScheduleReportRequest request)
        {
            var scheduledReport = new ScheduledReport
            {
                Id = Guid.NewGuid(),
                ReportId = Guid.Parse(request.ReportId),
                Schedule = request.Schedule,
                Recipients = request.Recipients,
                Format = request.Format,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty
            };

            _context.ScheduledReports.Add(scheduledReport);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<DashboardStatsResponse> GetDashboardStatsAsync()
        {
            var today = DateTime.Today;

            return new DashboardStatsResponse
            {
                TotalPatients = await _context.Patients.CountAsync(p => p.Status == "Active"),
                TodaysAppointments = await _context.Appointments.CountAsync(a => a.AppointmentDate.Date == DateTime.Today),
                TodaysAdmissions = await _context.Admissions.CountAsync(a => a.AdmissionDate.Date == DateTime.Today),
                BedOccupancyRate = 78, // Calculate from beds
                TodaysRevenue = await _context.Payments
                    .Where(p => p.PaymentDate.Date == DateTime.Today && p.Status == "Completed")
                    .SumAsync(p => p.Amount),
                PendingLabResults = await _context.LabResults.CountAsync(lr => lr.Status == "Pending"),
                RecentActivities = await GetRecentActivitiesAsync()
            };
        }

        private List<RecentActivity> GetRecentActivitiesAsync()
        {
            var activities = new List<RecentActivity>();

            // Recent registrations
            var recentPatients = await _context.Patients
                .OrderByDescending(p => p.CreatedAt)
                .Take(5)
                .Select(p => new RecentActivity
                {
                    Time = p.CreatedAt,
                    Description = $"New patient registered: {p.FirstName} {p.LastName} (UHID: {p.UHID})",
                    Type = "Registration"
                })
                .ToListAsync();

            activities.AddRange(recentPatients);

            // Recent appointments
            var recentAppointments = await _context.Appointments
                .Include(a => a.Patient)
                .OrderByDescending(a => a.CreatedAt)
                .Take(5)
                .Select(a => new RecentActivity
                {
                    Time = a.CreatedAt,
                    Description = $"Appointment scheduled: {a.Patient.FirstName} {a.Patient.LastName} with Dr. {a.Doctor.FirstName} {a.Doctor.LastName}",
                    Type = "Appointment"
                })
                .ToListAsync();

            activities.AddRange(recentAppointments);

            // Recent admissions
            var recentAdmissions = await _context.Admissions
                .Include(a => a.Patient)
                .OrderByDescending(a => a.CreatedAt)
                .Take(5)
                .Select(a => new RecentActivity
                {
                    Time = a.CreatedAt,
                    Description = $"Patient admitted: {a.Patient.FirstName} {a.Patient.LastName}",
                    Type = "Admission"
                })
                .ToListAsync();

            activities.AddRange(recentAdmissions);

            return activities.OrderByDescending(a => a.Time).Take(10).ToList();
        }

        private ReportItem MapToReportItem(Report report)
        {
            return new ReportItem
            {
                Id = report.Id.ToString(),
                Title = report.Title,
                ReportType = report.ReportType,
                Status = report.Status,
                GeneratedAt = report.GeneratedAt,
                FilePath = report.FilePath
            };
        }
    }
}
