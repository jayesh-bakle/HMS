using MediCore.Application.Features.Billing.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Interfaces
{
    public interface ICollectionService
    {
        Task<CollectionSummaryResponse> GetCollectionSummaryAsync(DateTime? dateFrom, DateTime? dateTo);
        Task<DailyCollectionReportResponse> GetDailyCollectionReportAsync(DateTime reportDate);
        Task<OutstandingReportResponse> GetOutstandingReportAsync(DateTime? dateFrom, DateTime? dateTo, string status, int pageNumber, int pageSize);
        Task<AgingReportResponse> GetAgingReportAsync(DateTime asOfDate);
        Task<DailyCollectionReportResponse> GetCollectionReportAsync(DateTime dateFrom, DateTime dateTo);
        Task<CollectionSummaryResponse> GetCollectionSummaryAsync(DateTime? dateFrom, DateTime? dateTo);
        Task<DailyCollectionReportResponse> GetDailyCollectionReportAsync(DateTime reportDate);
    }
}
