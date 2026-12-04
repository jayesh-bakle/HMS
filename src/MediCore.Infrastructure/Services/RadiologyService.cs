using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Services
{
    public class RadiologyService : IRadiologyService
    {
        private readonly IApplicationDbContext _context;

        public RadiologyService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateRadiologyTestAsync(CreateRadiologyTestRequest request)
        {
            var radiologyTest = new RadiologyTest
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Category = request.Category,
                SubCategory = request.SubCategory,
                Description = request.Description,
                Unit = request.Unit,
                BodyPart = request.BodyPart,
                Modality = request.Modality,
                PreparationInstructions = request.PreparationInstructions,
                Price = request.Price,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = Guid.Empty
            };

            _context.RadiologyTests.Add(radiologyTest);
            await _context.SaveChangesAsync();

            return radiologyTest.Id.ToString();
        }

        public async Task<bool> UpdateRadiologyTestAsync(UpdateRadiologyTestRequest request)
        {
            if (!Guid.TryParse(request.RadiologyTestId, out var radiologyTestGuid))
                return false;

            var radiologyTest = await _context.RadiologyTests.FindAsync(Guid.Parse(request.RadiologyTestId));
            if (radiologyTest == null)
                return false;

            if (!string.IsNullOrEmpty(request.Name))
                radiologyTest.Name = request.Name;

            if (!string.IsNullOrEmpty(request.Category))
                radiologyTest.Category = request.Category;

            if (!string.IsNullOrEmpty(request.SubCategory))
                radiologyTest.SubCategory = request.SubCategory;

            if (!string.IsNullOrEmpty(request.Description))
                radiologyTest.Description = request.Description;

            if (!string.IsNullOrEmpty(request.Unit))
                radiologyTest.Unit = request.Unit;

            if (!string.IsNullOrEmpty(request.BodyPart))
                radiologyTest.BodyPart = request.BodyPart;

            if (!string.IsNullOrEmpty(request.Modality))
                radiologyTest.Modality = request.Modality;

            if (!string.IsNullOrEmpty(request.PreparationInstructions))
                radiologyTest.PreparationInstructions = request.PreparationInstructions;

            if (request.Price.HasValue)
                radiologyTest.Price = request.Price.Value;

            if (request.IsActive.HasValue)
                radiologyTest.IsActive = request.IsActive.Value;

            radiologyTest.UpdatedAt = DateTime.UtcNow;
            radiologyTest.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteRadiologyTestAsync(string radiologyTestId)
        {
            if (!Guid.TryParse(radiologyTestId, out var radiologyTestGuid))
                return false;

            var radiologyTest = await _context.RadiologyTests.FindAsync(Guid.Parse(radiologyTestId));
            if (radiologyTest == null)
                return false;

            radiologyTest.IsActive = false;
            radiologyTest.UpdatedAt = DateTime.UtcNow;
            radiologyTest.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<RadiologyTestResponse> GetRadiologyTestByIdAsync(string radiologyTestId)
        {
            if (!Guid.TryParse(radiologyTestId, out var radiologyTestGuid))
                return null;

            var radiologyTest = await _context.RadiologyTests.FindAsync(Guid.Parse(radiologyTestId));
            if (radiologyTest == null)
                return null;

            return MapToRadiologyTestResponse(radiologyTest);
        }

        public async Task<RadiologyTestListResponse> GetRadiologyTestListAsync(GetRadiologyTestListRequest request)
        {
            var query = _context.RadiologyTests.Where(rt => rt.IsActive);

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(rt => rt.Name.Contains(request.SearchTerm) || 
                                        rt.Category.Contains(request.SearchTerm));

            if (!string.IsNullOrEmpty(request.Category))
                query = query.Where(rt => rt.Category == request.Category);

            if (!string.IsNullOrEmpty(request.SubCategory))
                query = query.Where(rt => rt.SubCategory == request.SubCategory);

            if (!string.IsNullOrEmpty(request.BodyPart))
                query = query.Where(rt => rt.BodyPart == request.BodyPart);

            if (!string.IsNullOrEmpty(request.Modality))
                query = query.Where(rt => rt.Modality == request.Modality);

            if (request.IsActive.HasValue)
                query = query.Where(rt => rt.IsActive == request.IsActive.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var radiologyTests = await query
                .OrderBy(rt => rt.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(rt => MapToRadiologyTestResponse(rt))
                .ToListAsync();

            return new RadiologyTestListResponse
            {
                RadiologyTests = radiologyTests,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<string> CreateRadiologyOrderAsync(CreateRadiologyOrderRequest request)
        {
            if (!Guid.TryParse(request.PatientId, out var patientGuid))
                throw new ArgumentException("Invalid patient ID");

            if (!Guid.TryParse(request.DoctorId, out var doctorGuid))
                throw new ArgumentException("Invalid doctor ID");

            var radiologyOrder = new RadiologyOrder
            {
                Id = Guid.NewGuid(),
                PatientId = Guid.Parse(request.PatientId),
                DoctorId = Guid.Parse(request.DoctorId),
                AppointmentId = string.IsNullOrEmpty(request.AppointmentId) ? (Guid?)null : Guid.Parse(request.AppointmentId),
                OrderDate = request.OrderDate,
                Status = request.Status,
                Priority = request.Priority,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty
            };

            if (request.Items != null)
            {
                foreach (var item in request.Items)
                {
                    if (!Guid.TryParse(item.RadiologyTestId, out var radiologyTestGuid))
                        continue;

                    var radiologyTest = await _context.RadiologyTests.FindAsync(Guid.Parse(item.RadiologyTestId));
                    if (radiologyTest == null)
                        continue;

                    var item = new RadiologyOrderItem
                    {
                        Id = Guid.NewGuid(),
                        RadiologyOrderId = radiologyOrder.Id,
                        RadiologyTestId = Guid.Parse(item.RadiologyTestId),
                        Status = "Ordered"
                    };
                    radiologyOrder.RadiologyOrderItems.Add(item);
                }
            }

            _context.RadiologyOrders.Add(radiologyOrder);
            await _context.SaveChangesAsync();

            return radiologyOrder.Id.ToString();
        }

        public async Task<bool> UpdateRadiologyOrderAsync(UpdateRadiologyOrderRequest request)
        {
            if (!Guid.TryParse(request.RadiologyOrderId, out var radiologyOrderGuid))
                return false;

            var radiologyOrder = await _context.RadiologyOrders.FindAsync(Guid.Parse(request.RadiologyOrderId));
            if (radiologyOrder == null)
                return false;

            if (!string.IsNullOrEmpty(request.Status))
                radiologyOrder.Status = request.Status;

            if (!string.IsNullOrEmpty(request.Priority))
                radiologyOrder.Priority = request.Priority;

            if (!string.IsNullOrEmpty(request.Notes))
                radiologyOrder.Notes = request.Notes;

            radiologyOrder.UpdatedAt = DateTime.UtcNow;
            radiologyOrder.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string> CreateRadiologyResultAsync(CreateRadiologyResultRequest request)
        {
            if (!Guid.TryParse(request.RadiologyOrderItemId, out var radiologyOrderItemGuid))
                throw new ArgumentException("Invalid radiology order item ID");

            if (!Guid.TryParse(request.VerifiedBy, out var verifiedByGuid))
                throw new ArgumentException("Invalid verified by ID");

            var radiologyResult = new RadiologyResult
            {
                Id = Guid.NewGuid(),
                RadiologyOrderItemId = Guid.Parse(request.RadiologyOrderItemId),
                Findings = request.Findings,
                Impression = request.Impression,
                Recommendations = request.Recommendations,
                ReportedBy = Guid.Parse(request.ReportedBy),
                ImageUrls = request.ImageUrls,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty,
                Status = "Pending"
            };

            _context.RadiologyResults.Add(radiologyResult);
            await _context.SaveChangesAsync();

            return radiologyResult.Id.ToString();
        }

        public async Task<bool> UpdateRadiologyResultAsync(UpdateRadiologyResultRequest request)
        {
            if (!Guid.TryParse(request.RadiologyResultId, out var radiologyResultGuid))
                return false;

            var radiologyResult = await _context.RadiologyResults.FindAsync(Guid.Parse(request.RadiologyResultId));
            if (radiologyResult == null)
                return false;

            if (!string.IsNullOrEmpty(request.Findings))
                radiologyResult.Findings = request.Findings;

            if (!string.IsNullOrEmpty(request.Impression))
                radiologyResult.Impression = request.Impression;

            if (!string.IsNullOrEmpty(request.Recommendations))
                radiologyResult.Recommendations = request.Recommendations;

            if (request.ImageUrls != null)
                radiologyResult.ImageUrls = request.ImageUrls;

            if (!string.IsNullOrEmpty(request.Notes))
                radiologyResult.Notes = request.Notes;

            radiologyResult.UpdatedAt = DateTime.UtcNow;
            radiologyResult.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> VerifyRadiologyResultAsync(string radiologyResultId, string verifiedBy)
        {
            if (!Guid.TryParse(radiologyResultId, out var radiologyResultGuid))
                return false;

            if (!Guid.TryParse(verifiedBy, out var verifiedByGuid))
                return false;

            var radiologyResult = await _context.RadiologyResults.FindAsync(Guid.Parse(radiologyResultId));
            if (radiologyResult == null)
                return false;

            radiologyResult.IsVerified = true;
            radiologyResult.VerifiedAt = DateTime.UtcNow;
            radiologyResult.VerifiedBy = Guid.Parse(verifiedBy);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string> CreateRadiologyReportAsync(CreateRadiologyReportRequest request)
        {
            if (!Guid.TryParse(request.RadiologyResultId, out var radiologyResultGuid))
                throw new ArgumentException("Invalid radiology result ID");

            if (!Guid.TryParse(request.ReportedBy, out var reportedByGuid))
                throw new ArgumentException("Invalid reported by ID");

            var radiologyReport = new RadiologyReport
            {
                Id = Guid.NewGuid(),
                RadiologyResultId = Guid.Parse(request.RadiologyResultId),
                ReportedBy = Guid.Parse(request.ReportedBy),
                Findings = request.Findings,
                Impression = request.Impression,
                Recommendations = request.Recommendations,
                SignedBy = request.SignedBy,
                ImageUrls = request.ImageUrls,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty
            };

            _context.RadiologyReports.Add(radiologyReport);
            await _context.SaveChangesAsync();

            return radiologyReport.Id.ToString();
        }

        public async Task<RadiologyTestResponse> GetRadiologyTestByIdAsync(string radiologyTestId)
        {
            if (!Guid.TryParse(radiologyTestId, out var radiologyTestGuid))
                return null;

            var radiologyTest = await _context.RadiologyTests.FindAsync(Guid.Parse(radiologyTestId));
            if (radiologyTest == null)
                return null;

            return MapToRadiologyTestResponse(radiologyTest);
        }

        public async Task<RadiologyTestListResponse> GetRadiologyTestListAsync(GetRadiologyTestListRequest request)
        {
            var query = _context.RadiologyTests.Where(rt => rt.IsActive);

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(rt => rt.Name.Contains(request.SearchTerm) || 
                                        rt.Category.Contains(request.SearchTerm));

            if (!string.IsNullOrEmpty(request.Category))
                query = query.Where(rt => rt.Category == request.Category);

            if (!string.IsNullOrEmpty(request.SubCategory))
                query = query.Where(rt => rt.SubCategory == request.SubCategory);

            if (!string.IsNullOrEmpty(request.BodyPart))
                query = query.Where(rt => rt.BodyPart == request.BodyPart);

            if (!string.IsNullOrEmpty(request.Modality))
                query = query.Where(rt => rt.Modality == request.Modality);

            if (request.IsActive.HasValue)
                query = query.Where(rt => rt.IsActive == request.IsActive.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var radiologyTests = await query
                .OrderBy(rt => rt.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(rt => MapToRadiologyTestResponse(rt))
                .ToListAsync();

            return new RadiologyTestListResponse
            {
                RadiologyTests = radiologyTests,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<RadiologyOrderResponse> GetRadiologyOrderByIdAsync(string radiologyOrderId)
        {
            if (!Guid.TryParse(radiologyOrderId, out var radiologyOrderGuid))
                return null;

            var radiologyOrder = await _context.RadiologyOrders
                .Include(ro => ro.RadiologyOrderItems)
                    .ThenInclude(roi => roi.RadiologyTest)
                .Include(ro => ro.Patient)
                .Include(ro => ro.Doctor)
                .FirstOrDefaultAsync(ro => ro.Id == Guid.Parse(radiologyOrderId));

            if (radiologyOrder == null)
                return null;

            return MapToRadiologyOrderResponse(radiologyOrder);
        }

        public async Task<RadiologyOrderListResponse> GetRadiologyOrderListAsync(GetRadiologyOrderListRequest request)
        {
            var query = _context.RadiologyOrders
                .Include(ro => ro.RadiologyOrderItems)
                    .ThenInclude(roi => roi.RadiologyTest)
                .Include(ro => ro.Patient)
                .Include(ro => ro.Doctor)
                .Where(ro => ro.Status != "Cancelled");

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(ro => ro.Patient.FirstName.Contains(request.SearchTerm) || 
                                        ro.Patient.LastName.Contains(request.SearchTerm) ||
                                        ro.PONumber.Contains(request.SearchTerm));

            if (!string.IsNullOrEmpty(request.PatientId))
                query = query.Where(ro => ro.PatientId == Guid.Parse(request.PatientId));

            if (!string.IsNullOrEmpty(request.DoctorId))
                query = query.Where(ro => ro.DoctorId == Guid.Parse(request.DoctorId));

            if (!string.IsNullOrEmpty(request.Status))
                query = query.Where(ro => ro.Status == request.Status);

            if (request.DateFrom.HasValue)
                query = query.Where(ro => ro.OrderDate >= request.DateFrom.Value);

            if (request.DateTo.HasValue)
                query = query.Where(ro => ro.OrderDate <= request.DateTo.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var radiologyOrders = await query
                .Include(ro => ro.RadiologyOrderItems)
                    .ThenInclude(roi => roi.RadiologyTest)
                .Include(ro => ro.Patient)
                .Include(ro => ro.Doctor)
                .OrderByDescending(ro => ro.OrderDate)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(ro => MapToRadiologyOrderResponse(ro))
                .ToListAsync();

            return new RadiologyOrderListResponse
            {
                RadiologyOrders = radiologyOrders,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<RadiologyResultResponse> GetRadiologyResultByIdAsync(string radiologyResultId)
        {
            if (!Guid.TryParse(radiologyResultId, out var radiologyResultGuid))
                return null;

            var radiologyResult = await _context.RadiologyResults
                .Include(rr => rr.RadiologyOrderItem)
                    .ThenInclude(roi => roi.RadiologyTest)
                .Include(rr => rr.RadiologyOrder)
                .FirstOrDefaultAsync(rr => rr.Id == Guid.Parse(radiologyResultId));

            if (radiologyResult == null)
                return null;

            return MapToRadiologyResultResponse(radiologyResult);
        }

        public async Task<RadiologyResultListResponse> GetRadiologyResultListAsync(GetRadiologyResultListRequest request)
        {
            var query = _context.RadiologyResults
                .Include(rr => rr.RadiologyOrderItem)
                    .ThenInclude(roi => roi.RadiologyTest)
                .Include(rr => rr.RadiologyOrder)
                .Where(rr => rr.Status != "Cancelled");

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(rr => rr.Findings.Contains(request.SearchTerm) || 
                                        rr.Impression.Contains(request.SearchTerm));

            if (!string.IsNullOrEmpty(request.PatientId))
                query = query.Where(rr => rr.RadiologyOrder.PatientId == Guid.Parse(request.PatientId));

            if (!string.IsNullOrEmpty(request.DoctorId))
                query = query.Where(rr => rr.RadiologyOrder.DoctorId == Guid.Parse(request.DoctorId));

            if (!string.IsNullOrEmpty(request.Status))
                query = query.Where(rr => rr.Status == request.Status);

            if (request.IsVerified.HasValue)
                query = query.Where(rr => rr.IsVerified == request.IsVerified.Value);

            if (request.DateFrom.HasValue)
                query = query.Where(rr => rr.CreatedAt >= request.DateFrom.Value);

            if (request.DateTo.HasValue)
                query = query.Where(rr => rr.CreatedAt <= request.DateTo.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var radiologyResults = await query
                .Include(rr => rr.RadiologyOrderItem)
                    .ThenInclude(roi => roi.RadiologyTest)
                .Include(rr => rr.RadiologyOrder)
                .OrderByDescending(rr => rr.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(rr => MapToRadiologyResultResponse(rr))
                .ToListAsync();

            return new RadiologyResultListResponse
            {
                RadiologyResults = radiologyResults,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<RadiologyOrderListResponse> GetRadiologyOrdersByPatientAsync(string patientId, DateTime? dateFrom, DateTime? dateTo, string status)
        {
            if (!Guid.TryParse(patientId, out var patientGuid))
                return new RadiologyOrderListResponse();

            var query = _context.RadiologyOrders
                .Include(ro => ro.RadiologyOrderItems)
                    .ThenInclude(roi => roi.RadiologyTest)
                .Include(ro => ro.Doctor)
                .Where(ro => ro.PatientId == Guid.Parse(patientId));

            if (dateFrom.HasValue)
                query = query.Where(ro => ro.OrderDate >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(ro => ro.OrderDate <= dateTo.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(ro => ro.Status == status);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / 20);

            var radiologyOrders = await query
                .Include(ro => ro.RadiologyOrderItems)
                    .ThenInclude(roi => roi.RadiologyTest)
                .Include(ro => ro.Doctor)
                .OrderByDescending(ro => ro.OrderDate)
                .Select(ro => MapToRadiologyOrderResponse(ro))
                .ToListAsync();

            return new RadiologyOrderListResponse
            {
                RadiologyOrders = radiologyOrders,
                TotalCount = totalCount,
                PageNumber = 1,
                PageSize = 20,
                TotalPages = totalPages
            };
        }

        public async Task<RadiologyResultListResponse> GetRadiologyResultsByPatientAsync(string patientId, bool? isVerified, DateTime? dateFrom, DateTime? dateTo)
        {
            if (!Guid.TryParse(patientId, out var patientGuid))
                return new RadiologyResultListResponse();

            var query = _context.RadiologyResults
                .Include(rr => rr.RadiologyOrderItem)
                    .ThenInclude(roi => roi.RadiologyTest)
                .Include(rr => rr.RadiologyOrder)
                .Where(rr => rr.RadiologyOrder.PatientId == Guid.Parse(patientId));

            if (isVerified.HasValue)
                query = query.Where(rr => rr.IsVerified == isVerified.Value);

            if (dateFrom.HasValue)
                query = query.Where(rr => rr.CreatedAt >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(rr => rr.CreatedAt <= dateTo.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / 20);

            var radiologyResults = await query
                .Include(rr => rr.RadiologyOrderItem)
                    .ThenInclude(roi => roi.RadiologyTest)
                .Include(rr => rr.RadiologyOrder)
                .OrderByDescending(rr => rr.CreatedAt)
                .Select(rr => MapToRadiologyResultResponse(rr))
                .ToListAsync();

            return new RadiologyResultListResponse
            {
                RadiologyResults = radiologyResults,
                TotalCount = totalCount,
                PageNumber = 1,
                PageSize = 20,
                TotalPages = totalPages
            };
        }

        public async Task<RadiologyResultListResponse> GetRadiologyResultsByDoctorAsync(string doctorId, DateTime? dateFrom, DateTime? dateTo, bool? isVerified)
        {
            if (!Guid.TryParse(doctorId, out var doctorGuid))
                return new RadiologyResultListResponse();

            var query = _context.RadiologyResults
                .Include(rr => rr.RadiologyOrderItem)
                    .ThenInclude(roi => roi.RadiologyTest)
                .Include(rr => rr.RadiologyOrder)
                .Where(rr => rr.RadiologyOrder.DoctorId == Guid.Parse(doctorId));

            if (dateFrom.HasValue)
                query = query.Where(rr => rr.CreatedAt >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(rr => rr.CreatedAt <= dateTo.Value);

            if (isVerified.HasValue)
                query = query.Where(rr => rr.IsVerified == isVerified.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / 20);

            var radiologyResults = await query
                .Include(rr => rr.RadiologyOrderItem)
                    .ThenInclude(roi => roi.RadiologyTest)
                .Include(rr => rr.RadiologyOrder)
                .OrderByDescending(rr => rr.CreatedAt)
                .Select(rr => MapToRadiologyResultResponse(rr))
                .ToListAsync();

            return new RadiologyResultListResponse
            {
                RadiologyResults = radiologyResults,
                TotalCount = totalCount,
                PageNumber = 1,
                PageSize = 20,
                TotalPages = totalPages
            };
        }

        public async Task<RadiologyTestResponse> MapToRadiologyTestResponse(RadiologyTest radiologyTest)
        {
            return new RadiologyTestResponse
            {
                Id = radiologyTest.Id.ToString(),
                Name = radiologyTest.Name,
                Category = radiologyTest.Category,
                SubCategory = radiologyTest.SubCategory,
                Description = radiologyTest.Description,
                Unit = radiologyTest.Unit,
                BodyPart = radiologyTest.BodyPart,
                Modality = radiologyTest.Modality,
                PreparationInstructions = radiologyTest.PreparationInstructions,
                Price = radiologyTest.Price,
                IsActive = radiologyTest.IsActive,
                CreatedAt = radiologyTest.CreatedAt,
                CreatedBy = radiologyTest.CreatedBy.ToString()
            };
        }

        public async Task<RadiologyOrderResponse> MapToRadiologyOrderResponse(RadiologyOrder radiologyOrder)
        {
            var items = new List<RadiologyOrderItemResponse>();
            if (radiologyOrder.RadiologyOrderItems != null)
            {
                foreach (var item in radiologyOrder.RadiologyOrderItems)
                {
                    items.Add(new RadiologyOrderItemResponse
                    {
                        Id = item.Id.ToString(),
                        RadiologyOrderId = item.RadiologyOrderId.ToString(),
                        RadiologyTestId = item.RadiologyTestId.ToString(),
                        RadiologyTestName = item.RadiologyTest?.Name ?? string.Empty,
                        Status = item.Status,
                        ResultId = item.ResultId?.ToString(),
                        Findings = item.Findings,
                        Impression = item.Impression,
                        IsVerified = item.IsVerified,
                        VerifiedBy = item.VerifiedBy?.ToString(),
                        VerifiedAt = item.VerifiedAt,
                        ImageUrls = item.ImageUrls,
                        Notes = item.Notes
                    });
                }
            }

            return new RadiologyOrderResponse
            {
                Id = radiologyOrder.Id.ToString(),
                PatientId = radiologyOrder.PatientId.ToString(),
                PatientName = radiologyOrder.Patient?.FirstName + " " + radiologyOrder.Patient?.LastName ?? string.Empty,
                DoctorId = radiologyOrder.DoctorId.ToString(),
                DoctorName = radiologyOrder.Doctor?.FirstName + " " + radiologyOrder.Doctor?.LastName ?? string.Empty,
                OrderDate = radiologyOrder.OrderDate,
                Status = radiologyOrder.Status,
                Priority = radiologyOrder.Priority,
                Notes = radiologyOrder.Notes,
                Items = items,
                CreatedAt = radiologyOrder.CreatedAt,
                CreatedBy = radiologyOrder.CreatedBy.ToString()
            };
        }

        public async Task<RadiologyResultResponse> MapToRadiologyResultResponse(RadiologyResult radiologyResult)
        {
            return new RadiologyResultResponse
            {
                Id = radiologyResult.Id.ToString(),
                RadiologyOrderItemId = radiologyResult.RadiologyOrderItemId.ToString(),
                RadiologyOrderNumber = radiologyResult.RadiologyOrder?.PONumber ?? string.Empty,
                RadiologyTestId = radiologyResult.RadiologyTestId.ToString(),
                RadiologyTestName = radiologyResult.RadiologyTest?.Name ?? string.Empty,
                Findings = radiologyResult.Findings,
                Impression = radiologyResult.Impression,
                Recommendations = radiologyResult.Recommendations,
                ReportedBy = radiologyResult.ReportedBy.ToString(),
                ReportedAt = radiologyResult.ReportedAt,
                IsVerified = radiologyResult.IsVerified,
                VerifiedBy = radiologyResult.VerifiedBy?.ToString(),
                VerifiedAt = radiologyResult.VerifiedAt,
                ImageUrls = radiologyResult.ImageUrls,
                Notes = radiologyResult.Notes
            };
        }
    }
}
