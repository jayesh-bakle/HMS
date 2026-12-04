using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Services
{
    public class LabTestService : ILabTestService
    {
        private readonly IApplicationDbContext _context;

        public LabTestService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateLabTestAsync(CreateLabTestRequest request)
        {
            var labTest = new LabTest
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Category = request.Category,
                SubCategory = request.SubCategory,
                Description = request.Description,
                Unit = request.Unit,
                ReferenceRangeMin = request.ReferenceRangeMin,
                ReferenceRangeMax = request.ReferenceRangeMax,
                ReferenceUnit = request.ReferenceUnit,
                NormalRangeText = request.NormalRangeText,
                Price = request.Price,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = Guid.Empty
            };

            _context.LabTests.Add(labTest);
            await _context.SaveChangesAsync();

            return labTest.Id.ToString();
        }

        public async Task<bool> UpdateLabTestAsync(UpdateLabTestRequest request)
        {
            if (!Guid.TryParse(request.LabTestId, out var labTestGuid))
                return false;

            var labTest = await _context.LabTests.FindAsync(Guid.Parse(request.LabTestId));
            if (labTest == null)
                return false;

            if (!string.IsNullOrEmpty(request.Name))
                labTest.Name = request.Name;

            if (!string.IsNullOrEmpty(request.Category))
                labTest.Category = request.Category;

            if (!string.IsNullOrEmpty(request.SubCategory))
                labTest.SubCategory = request.SubCategory;

            if (!string.IsNullOrEmpty(request.Description))
                labTest.Description = request.Description;

            if (!string.IsNullOrEmpty(request.Unit))
                labTest.Unit = request.Unit;

            if (request.ReferenceRangeMin.HasValue)
                labTest.ReferenceRangeMin = request.ReferenceRangeMin.Value;

            if (request.ReferenceRangeMax.HasValue)
                labTest.ReferenceRangeMax = request.ReferenceRangeMax.Value;

            if (!string.IsNullOrEmpty(request.ReferenceUnit))
                labTest.ReferenceUnit = request.ReferenceUnit;

            if (!string.IsNullOrEmpty(request.NormalRangeText))
                labTest.NormalRangeText = request.NormalRangeText;

            if (request.Price.HasValue)
                labTest.Price = request.Price.Value;

            if (request.IsActive.HasValue)
                labTest.IsActive = request.IsActive.Value;

            labTest.UpdatedAt = DateTime.UtcNow;
            labTest.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteLabTestAsync(string labTestId)
        {
            if (!Guid.TryParse(labTestId, out var labTestGuid))
                return false;

            var labTest = await _context.LabTests.FindAsync(Guid.Parse(labTestId));
            if (labTest == null)
                return false;

            labTest.IsActive = false;
            labTest.UpdatedAt = DateTime.UtcNow;
            labTest.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<LabTestResponse> GetLabTestByIdAsync(string labTestId)
        {
            if (!Guid.TryParse(labTestId, out var labTestGuid))
                return null;

            var labTest = await _context.LabTests.FindAsync(Guid.Parse(labTestId));
            if (labTest == null)
                return null;

            return MapToLabTestResponse(labTest);
        }

        public async Task<LabTestListResponse> GetLabTestListAsync(GetLabTestListRequest request)
        {
            var query = _context.LabTests.Where(lt => lt.IsActive);

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(lt => lt.Name.Contains(request.SearchTerm) || 
                                        lt.Category.Contains(request.SearchTerm));

            if (!string.IsNullOrEmpty(request.Category))
                query = query.Where(lt => lt.Category == request.Category);

            if (!string.IsNullOrEmpty(request.SubCategory))
                query = query.Where(lt => lt.SubCategory == request.SubCategory);

            if (request.IsActive.HasValue)
                query = query.Where(lt => lt.IsActive == request.IsActive.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var labTests = await query
                .OrderBy(lt => lt.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(lt => MapToLabTestResponse(lt))
                .ToListAsync();

            return new LabTestListResponse
            {
                LabTests = labTests,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<string> CreateLabOrderAsync(CreateLabOrderRequest request)
        {
            if (!Guid.TryParse(request.PatientId, out var patientGuid))
                throw new ArgumentException("Invalid patient ID");

            if (!Guid.TryParse(request.DoctorId, out var doctorGuid))
                throw new ArgumentException("Invalid doctor ID");

            var labOrder = new LabOrder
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
                    if (!Guid.TryParse(item.LabTestId, out var labTestGuid))
                        continue;

                    var labTest = await _context.LabTests.FindAsync(Guid.Parse(item.LabTestId));
                    if (labTest == null)
                        continue;

                    var item = new LabOrderItem
                    {
                        Id = Guid.NewGuid(),
                        LabOrderId = labOrder.Id,
                        LabTestId = Guid.Parse(item.LabTestId),
                        Status = "Ordered"
                    };
                    labOrder.LabOrderItems.Add(item);
                }
            }

            _context.LabOrders.Add(labOrder);
            await _context.SaveChangesAsync();

            return labOrder.Id.ToString();
        }

        public async Task<bool> UpdateLabOrderAsync(UpdateLabOrderRequest request)
        {
            if (!Guid.TryParse(request.LabOrderId, out var labOrderGuid))
                return false;

            var labOrder = await _context.LabOrders.FindAsync(Guid.Parse(request.LabOrderId));
            if (labOrder == null)
                return false;

            if (!string.IsNullOrEmpty(request.Status))
                labOrder.Status = request.Status;

            if (!string.IsNullOrEmpty(request.Priority))
                labOrder.Priority = request.Priority;

            if (!string.IsNullOrEmpty(request.Notes))
                labOrder.Notes = request.Notes;

            labOrder.UpdatedAt = DateTime.UtcNow;
            labOrder.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string> CreateLabSampleAsync(CreateLabSampleRequest request)
        {
            if (!Guid.TryParse(request.LabOrderId, out var labOrderGuid))
                throw new ArgumentException("Invalid lab order ID");

            if (!Guid.TryParse(request.LabTestId, out var labTestGuid))
                throw new ArgumentException("Invalid lab test ID");

            var labSample = new LabSample
            {
                Id = Guid.NewGuid(),
                LabOrderId = Guid.Parse(request.LabOrderId),
                LabTestId = Guid.Parse(request.LabTestId),
                SampleType = request.SampleType,
                ContainerType = request.ContainerType,
                CollectedBy = request.CollectedBy,
                CollectedAt = request.CollectedAt,
                Notes = request.Notes,
                Status = "Collected",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty
            };

            _context.LabSamples.Add(labSample);
            await _context.SaveChangesAsync();

            return labSample.Id.ToString();
        }

        public async Task<bool> UpdateLabSampleAsync(UpdateLabSampleRequest request)
        {
            if (!Guid.TryParse(request.LabSampleId, out var labSampleGuid))
                return false;

            var labSample = await _context.LabSamples.FindAsync(Guid.Parse(request.LabSampleId));
            if (labSample == null)
                return false;

            if (!string.IsNullOrEmpty(request.SampleType))
                labSample.SampleType = request.SampleType;

            if (!string.IsNullOrEmpty(request.ContainerType))
                labSample.ContainerType = request.ContainerType;

            if (!string.IsNullOrEmpty(request.CollectedBy))
                labSample.CollectedBy = request.CollectedBy;

            if (request.CollectedAt.HasValue)
                labSample.CollectedAt = request.CollectedAt.Value;

            if (!string.IsNullOrEmpty(request.Notes))
                labSample.Notes = request.Notes;

            labSample.UpdatedAt = DateTime.UtcNow;
            labSample.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string> CreateLabResultAsync(CreateLabResultRequest request)
        {
            if (!Guid.TryParse(request.LabOrderItemId, out var labOrderItemGuid))
                throw new ArgumentException("Invalid lab order item ID");

            if (!Guid.TryParse(request.LabSampleId, out var labSampleGuid))
                throw new ArgumentException("Invalid lab sample ID");

            var labResult = new LabResult
            {
                Id = Guid.NewGuid(),
                LabOrderItemId = Guid.Parse(request.LabOrderItemId),
                LabSampleId = Guid.Parse(request.LabSampleId),
                ResultValue = request.ResultValue,
                ResultText = request.ResultText,
                IsAbnormal = request.IsAbnormal,
                VerifiedBy = request.VerifiedBy,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty,
                Status = "Pending"
            };

            _context.LabResults.Add(labResult);
            await _context.SaveChangesAsync();

            return labResult.Id.ToString();
        }

        public async Task<bool> UpdateLabResultAsync(UpdateLabResultRequest request)
        {
            if (!Guid.TryParse(request.LabResultId, out var labResultGuid))
                return false;

            var labResult = await _context.LabResults.FindAsync(Guid.Parse(request.LabResultId));
            if (labResult == null)
                return false;

            if (!string.IsNullOrEmpty(request.ResultValue))
                labResult.ResultValue = request.ResultValue;

            if (!string.IsNullOrEmpty(request.ResultText))
                labResult.ResultText = request.ResultText;

            labResult.IsAbnormal = request.IsAbnormal;

            if (request.IsVerified.HasValue)
            {
                labResult.IsVerified = request.IsVerified.Value;
                if (request.IsVerified.Value)
                {
                    labResult.VerifiedAt = DateTime.UtcNow;
                    labResult.VerifiedBy = Guid.Parse(request.VerifiedBy);
                }
            }

            if (!string.IsNullOrEmpty(request.VerifiedBy))
                labResult.VerifiedBy = request.VerifiedBy;

            if (!string.IsNullOrEmpty(request.Notes))
                labResult.Notes = request.Notes;

            labResult.UpdatedAt = DateTime.UtcNow;
            labResult.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> VerifyLabResultAsync(string labResultId, string verifiedBy)
        {
            if (!Guid.TryParse(labResultId, out var labResultGuid))
                return false;

            var labResult = await _context.LabResults.FindAsync(Guid.Parse(labResultId));
            if (labResult == null)
                return false;

            labResult.IsVerified = true;
            labResult.VerifiedAt = DateTime.UtcNow;
            labResult.VerifiedBy = Guid.Parse(verifiedBy);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteLabTestAsync(string labTestId)
        {
            if (!Guid.TryParse(labTestId, out var labTestGuid))
                return false;

            var labTest = await _context.LabTests.FindAsync(Guid.Parse(labTestId));
            if (labTest == null)
                return false;

            labTest.IsActive = false;
            labTest.UpdatedAt = DateTime.UtcNow;
            labTest.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteLabOrderAsync(string labOrderId)
        {
            if (!Guid.TryParse(labOrderId, out var labOrderGuid))
                return false;

            var labOrder = await _context.LabOrders.FindAsync(Guid.Parse(labOrderId));
            if (labOrder == null)
                return false;

            labOrder.Status = "Cancelled";
            labOrder.UpdatedAt = DateTime.UtcNow;
            labOrder.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteLabSampleAsync(string labSampleId)
        {
            if (!Guid.TryParse(labSampleId, out var labSampleGuid))
                return false;

            var labSample = await _context.LabSamples.FindAsync(Guid.Parse(labSampleId));
            if (labSample == null)
                return false;

            labSample.Status = "Cancelled";
            labSample.UpdatedAt = DateTime.UtcNow;
            labSample.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteLabResultAsync(string labResultId)
        {
            if (!Guid.TryParse(labResultId, out var labResultGuid))
                return false;

            var labResult = await _context.LabResults.FindAsync(Guid.Parse(labResultId));
            if (labResult == null)
                return false;

            labResult.Status = "Cancelled";
            labResult.UpdatedAt = DateTime.UtcNow;
            labResult.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<LabTestResponse> GetLabTestByIdAsync(string labTestId)
        {
            if (!Guid.TryParse(labTestId, out var labTestGuid))
                return null;

            var labTest = await _context.LabTests.FindAsync(Guid.Parse(labTestId));
            if (labTest == null)
                return null;

            return MapToLabTestResponse(labTest);
        }

        public async Task<LabTestListResponse> GetLabTestListAsync(GetLabTestListQuery request)
        {
            var query = _context.LabTests.Where(lt => lt.IsActive);

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(lt => lt.Name.Contains(request.SearchTerm) || 
                                        lt.Category.Contains(request.SearchTerm));

            if (!string.IsNullOrEmpty(request.Category))
                query = query.Where(lt => lt.Category == request.Category);

            if (!string.IsNullOrEmpty(request.SubCategory))
                query = query.Where(lt => lt.SubCategory == request.SubCategory);

            if (request.IsActive.HasValue)
                query = query.Where(lt => lt.IsActive == request.IsActive.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var labTests = await query
                .OrderBy(lt => lt.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(lt => MapToLabTestResponse(lt))
                .ToListAsync();

            return new LabTestListResponse
            {
                LabTests = labTests,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<LabOrderResponse> GetLabOrderByIdAsync(string labOrderId)
        {
            if (!Guid.TryParse(labOrderId, out var labOrderGuid))
                return null;

            var labOrder = await _context.LabOrders
                .Include(lo => lo.LabOrderItems)
                    .ThenInclude(loi => loi.LabTest)
                .Include(lo => lo.Patient)
                .Include(lo => lo.Doctor)
                .FirstOrDefaultAsync(lo => lo.Id == Guid.Parse(labOrderId));

            if (labOrder == null)
                return null;

            return MapToLabOrderResponse(labOrder);
        }

        public async Task<LabOrderListResponse> GetLabOrderListAsync(GetLabOrderListQuery request)
        {
            var query = _context.LabOrders
                .Include(lo => lo.LabOrderItems)
                    .ThenInclude(loi => loi.LabTest)
                .Include(lo => lo.Patient)
                .Include(lo => lo.Doctor)
                .Where(lo => lo.Status != "Cancelled");

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(lo => lo.Patient.FirstName.Contains(request.SearchTerm) || 
                                        lo.Patient.LastName.Contains(request.SearchTerm) ||
                                        lo.PONumber.Contains(request.SearchTerm));

            if (!string.IsNullOrEmpty(request.PatientId))
                query = query.Where(lo => lo.PatientId == Guid.Parse(request.PatientId));

            if (!string.IsNullOrEmpty(request.DoctorId))
                query = query.Where(lo => lo.DoctorId == Guid.Parse(request.DoctorId));

            if (!string.IsNullOrEmpty(request.Status))
                query = query.Where(lo => lo.Status == request.Status);

            if (request.DateFrom.HasValue)
                query = query.Where(lo => lo.OrderDate >= request.DateFrom.Value);

            if (request.DateTo.HasValue)
                query = query.Where(lo => lo.OrderDate <= request.DateTo.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var labOrders = await query
                .Include(lo => lo.LabOrderItems)
                    .ThenInclude(loi => loi.LabTest)
                .Include(lo => lo.Patient)
                .Include(lo => lo.Doctor)
                .OrderByDescending(lo => lo.OrderDate)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(lo => MapToLabOrderResponse(lo))
                .ToListAsync();

            return new LabOrderListResponse
            {
                LabOrders = labOrders,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<LabSampleResponse> GetLabSampleByIdAsync(string labSampleId)
        {
            if (!Guid.TryParse(labSampleId, out var labSampleGuid))
                return null;

            var labSample = await _context.LabSamples.FindAsync(Guid.Parse(labSampleId));
            if (labSample == null)
                return null;

            return MapToLabSampleResponse(labSample);
        }

        public async Task<LabResultResponse> GetLabResultByIdAsync(string labResultId)
        {
            if (!Guid.TryParse(labResultId, out var labResultGuid))
                return null;

            var labResult = await _context.LabResults
                .Include(lr => lr.LabOrderItem)
                    .ThenInclude(loi => loi.LabTest)
                .Include(lr => lr.LabSample)
                .FirstOrDefaultAsync(lr => lr.Id == Guid.Parse(labResultId));

            if (labResult == null)
                return null;

            return MapToLabResultResponse(labResult);
        }

        public async Task<LabResultListResponse> GetLabResultListAsync(GetLabResultListQuery request)
        {
            var query = _context.LabResults
                .Include(lr => lr.LabOrderItem)
                    .ThenInclude(loi => loi.LabTest)
                .Include(lr => lr.LabSample)
                .Where(lr => lr.Status != "Cancelled");

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(lr => lr.ResultValue.Contains(request.SearchTerm) || 
                                        lr.LabTest.Name.Contains(request.SearchTerm));

            if (!string.IsNullOrEmpty(request.PatientId))
                query = query.Where(lr => lr.LabSample.LabOrder.PatientId == Guid.Parse(request.PatientId));

            if (!string.IsNullOrEmpty(request.DoctorId))
                query = query.Where(lr => lr.LabSample.LabOrder.DoctorId == Guid.Parse(request.DoctorId));

            if (request.IsAbnormal.HasValue)
                query = query.Where(lr => lr.IsAbnormal == request.IsAbnormal.Value);

            if (request.IsVerified.HasValue)
                query = query.Where(lr => lr.IsVerified == request.IsVerified.Value);

            if (request.DateFrom.HasValue)
                query = query.Where(lr => lr.CreatedAt >= request.DateFrom.Value);

            if (request.DateTo.HasValue)
                query = query.Where(lr => lr.CreatedAt <= request.DateTo.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var labResults = await query
                .Include(lr => lr.LabOrderItem)
                    .ThenInclude(loi => loi.LabTest)
                .Include(lr => lr.LabSample)
                .OrderByDescending(lr => lr.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(lr => MapToLabResultResponse(lr))
                .ToListAsync();

            return new LabResultListResponse
            {
                LabResults = labResults,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<LabSampleResponse> GetLabSampleByIdAsync(string labSampleId)
        {
            if (!Guid.TryParse(labSampleId, out var labSampleGuid))
                return null;

            var labSample = await _context.LabSamples.FindAsync(Guid.Parse(labSampleId));
            if (labSample == null)
                return null;

            return MapToLabSampleResponse(labSample);
        }

        private LabTestResponse MapToLabTestResponse(LabTest labTest)
        {
            return new LabTestResponse
            {
                Id = labTest.Id.ToString(),
                Name = labTest.Name,
                Category = labTest.Category,
                SubCategory = labTest.SubCategory,
                Description = labTest.Description,
                Unit = labTest.Unit,
                ReferenceRangeMin = labTest.ReferenceRangeMin,
                ReferenceRangeMax = labTest.ReferenceRangeMax,
                ReferenceUnit = labTest.ReferenceUnit,
                NormalRangeText = labTest.NormalRangeText,
                Price = labTest.Price,
                IsActive = labTest.IsActive,
                CreatedAt = labTest.CreatedAt,
                CreatedBy = labTest.CreatedBy.ToString()
            };
        }

        public async Task<LabOrderResponse> MapToLabOrderResponse(LabOrder labOrder)
        {
            var items = new List<LabOrderItemResponse>();
            if (labOrder.LabOrderItems != null)
            {
                foreach (var item in labOrder.LabOrderItems)
                {
                    items.Add(new LabOrderItemResponse
                    {
                        Id = item.Id.ToString(),
                        LabOrderId = item.LabOrderId.ToString(),
                        LabTestId = item.LabTestId.ToString(),
                        LabTestName = item.LabTest?.Name ?? string.Empty,
                        Status = item.Status,
                        LabSampleId = item.LabSampleId?.ToString(),
                        ResultValue = item.ResultValue,
                        ResultText = item.ResultText,
                        IsAbnormal = item.IsAbnormal,
                        IsVerified = item.IsVerified,
                        VerifiedBy = item.VerifiedBy?.ToString(),
                        VerifiedAt = item.VerifiedAt,
                        Notes = item.Notes
                    });
                }
            }

            return new LabOrderResponse
            {
                Id = labOrder.Id.ToString(),
                PatientId = labOrder.PatientId.ToString(),
                PatientName = labOrder.Patient?.FirstName + " " + labOrder.Patient?.LastName ?? string.Empty,
                DoctorId = labOrder.DoctorId.ToString(),
                DoctorName = labOrder.Doctor?.FirstName + " " + labOrder.Doctor?.LastName ?? string.Empty,
                OrderDate = labOrder.OrderDate,
                Status = labOrder.Status,
                Priority = labOrder.Priority,
                Notes = labOrder.Notes,
                Items = items,
                CreatedAt = labOrder.CreatedAt,
                CreatedBy = labOrder.CreatedBy.ToString()
            };
        }

        public async Task<LabSampleResponse> MapToLabSampleResponse(LabSample labSample)
        {
            return new LabSampleResponse
            {
                Id = labSample.Id.ToString(),
                LabOrderId = labSample.LabOrderId.ToString(),
                LabOrderNumber = labSample.LabOrder?.PONumber ?? string.Empty,
                LabTestId = labSample.LabTestId.ToString(),
                LabTestName = labSample.LabTest?.Name ?? string.Empty,
                SampleType = labSample.SampleType,
                ContainerType = labSample.ContainerType,
                CollectedBy = labSample.CollectedBy,
                CollectedAt = labSample.CollectedAt,
                Notes = labSample.Notes,
                Status = labSample.Status,
                CreatedAt = labSample.CreatedAt,
                CreatedBy = labSample.CreatedBy.ToString()
            };
        }

        public async Task<LabResultResponse> MapToLabResultResponse(LabResult labResult)
        {
            return new LabResultResponse
            {
                Id = labResult.Id.ToString(),
                LabOrderItemId = labResult.LabOrderItemId.ToString(),
                LabOrderNumber = labResult.LabOrderItem?.LabOrder?.PONumber ?? string.Empty,
                LabTestId = labResult.LabTestId.ToString(),
                LabTestName = labResult.LabTest?.Name ?? string.Empty,
                LabSampleId = labResult.LabSampleId.ToString(),
                ResultValue = labResult.ResultValue,
                ResultText = labResult.ResultText,
                IsAbnormal = labResult.IsAbnormal,
                IsVerified = labResult.IsVerified,
                VerifiedBy = labResult.VerifiedBy?.ToString(),
                VerifiedAt = labResult.VerifiedAt,
                Notes = labResult.Notes,
                ImageUrls = labResult.ImageUrls,
                Notes = labResult.Notes
            };
        }
    }
}
