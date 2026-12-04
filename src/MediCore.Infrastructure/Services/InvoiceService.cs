using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IApplicationDbContext _context;

        public InvoiceService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateInvoiceAsync(CreateInvoiceRequest request)
        {
            // Validate patient exists
            if (!Guid.TryParse(request.PatientId, out var patientGuid))
                throw new ArgumentException("Invalid patient ID");

            var patient = await _context.Patients.FindAsync(Guid.Parse(request.PatientId));
            if (patient == null)
                throw new ArgumentException("Patient not found");

            // Generate invoice number
            var invoiceNumber = await GenerateInvoiceNumberAsync("HOSP001");

            var invoice = new Invoice
            {
                Id = Guid.NewGuid(),
                InvoiceNumber = invoiceNumber,
                PatientId = Guid.Parse(request.PatientId),
                InvoiceDate = request.InvoiceDate,
                TotalAmount = request.TotalAmount,
                PaidAmount = request.PaidAmount,
                BalanceAmount = request.BalanceAmount,
                Status = request.Status,
                DueDate = request.DueDate,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty, // TODO: Get from current user context
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = Guid.Empty
            };

            if (request.Items != null)
            {
                foreach (var item in request.Items)
                {
                    var invoiceItem = new InvoiceItem
                    {
                        Id = Guid.NewGuid(),
                        InvoiceId = invoice.Id,
                        ItemType = item.ItemType,
                        ItemId = item.ItemId,
                        Description = item.Description,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        DiscountAmount = item.DiscountAmount,
                        TaxAmount = item.TaxAmount,
                        TotalAmount = item.TotalAmount
                    };
                    invoice.InvoiceItems.Add(invoiceItem);
                }

            // Calculate totals
            invoice.TotalAmount = invoice.InvoiceItems.Sum(i => i.TotalAmount);
            invoice.BalanceAmount = invoice.TotalAmount - invoice.PaidAmount;

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            return invoice.Id.ToString();
        }

        public async Task<bool> UpdateInvoiceAsync(UpdateInvoiceRequest request)
        {
            if (!Guid.TryParse(request.InvoiceId, out var invoiceGuid))
                return false;

            var invoice = await _context.Invoices.FindAsync(Guid.Parse(request.InvoiceId));
            if (invoice == null)
                return false;

            if (request.TotalAmount.HasValue)
                invoice.TotalAmount = request.TotalAmount.Value;

            if (request.PaidAmount.HasValue)
                invoice.PaidAmount = request.PaidAmount.Value;

            if (request.BalanceAmount.HasValue)
                invoice.BalanceAmount = request.BalanceAmount.Value;

            if (!string.IsNullOrEmpty(request.Status))
                invoice.Status = request.Status;

            if (request.DueDate.HasValue)
                invoice.DueDate = request.DueDate.Value;

            if (!string.IsNullOrEmpty(request.Notes))
                invoice.Notes = request.Notes;

            invoice.UpdatedAt = DateTime.UtcNow;
            invoice.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteInvoiceAsync(string invoiceId)
        {
            if (!Guid.TryParse(invoiceId, out var invoiceGuid))
                return false;

            var invoice = await _context.Invoices.FindAsync(Guid.Parse(invoiceId));
            if (invoice == null)
                return false;

            // Soft delete
            invoice.Status = "Cancelled";
            invoice.UpdatedAt = DateTime.UtcNow;
            invoice.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> VoidInvoiceAsync(string invoiceId, string reason)
        {
            if (!Guid.TryParse(invoiceId, out var invoiceGuid))
                return false;

            var invoice = await _context.Invoices.FindAsync(Guid.Parse(invoiceId));
            if (invoice == null)
                return false;

            invoice.Status = "Voided";
            invoice.UpdatedAt = DateTime.UtcNow;
            invoice.UpdatedBy = Guid.Empty;

            // TODO: Add void reason to notes
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<InvoiceResponse> GetInvoiceByIdAsync(string invoiceId)
        {
            if (!Guid.TryParse(invoiceId, out var invoiceGuid))
                return null;

            var invoice = await _context.Invoices
                .Include(i => i.InvoiceItems)
                .FirstOrDefaultAsync(i => i.Id == Guid.Parse(invoiceId));

            if (invoice == null)
                return null;

            return MapToInvoiceResponse(invoice);
        }

        public async Task<InvoiceListResponse> GetInvoiceListAsync(InvoiceListRequest request)
        {
            var query = _context.Invoices
                .Include(i => i.Patient)
                .Include(i => i.InvoiceItems)
                .Where(i => i.Status != "Deleted");

            if (!string.IsNullOrEmpty(request.SearchTerm))
                query = query.Where(i => i.InvoiceNumber.Contains(request.SearchTerm) || 
                                        i.Patient.FirstName.Contains(request.SearchTerm) ||
                                        i.Patient.LastName.Contains(request.SearchTerm));

            if (!string.IsNullOrEmpty(request.PatientId))
                query = query.Where(i => i.PatientId == Guid.Parse(request.PatientId));

            if (!string.IsNullOrEmpty(request.InvoiceNumber))
                query = query.Where(i => i.InvoiceNumber.Contains(request.InvoiceNumber));

            if (request.InvoiceDateFrom.HasValue)
                query = query.Where(i => i.InvoiceDate >= request.InvoiceDateFrom.Value);

            if (request.InvoiceDateTo.HasValue)
                query = query.Where(i => i.InvoiceDate <= request.InvoiceDateTo.Value);

            if (!string.IsNullOrEmpty(request.Status))
                query = query.Where(i => i.Status == request.Status);

            // Apply sorting
            query = request.SortOrder?.ToLower() == "asc"
                ? query.OrderBy(i => EF.Property<object>(i, request.SortBy))
                : query.OrderByDescending(i => EF.Property<object>(i, request.SortBy));

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

            var invoices = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(i => MapToInvoiceResponse(i))
                .ToListAsync();

            return new InvoiceListResponse
            {
                Invoices = invoices,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = totalPages
            };
        }

        public async Task<InvoiceListResponse> GetInvoicesByPatientAsync(string patientId, DateTime? dateFrom, DateTime? dateTo, string status, int pageNumber, int pageSize, string sortBy, string sortOrder)
        {
            if (!Guid.TryParse(patientId, out var patientGuid))
                return new InvoiceListResponse();

            var query = _context.Invoices
                .Include(i => i.InvoiceItems)
                .Where(i => i.PatientId == Guid.Parse(patientId));

            if (dateFrom.HasValue)
                query = query.Where(i => i.InvoiceDate >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(i => i.InvoiceDate <= dateTo.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(i => i.Status == status);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var invoices = await _context.Invoices
                .Include(i => i.InvoiceItems)
                .Where(i => i.PatientId == Guid.Parse(patientId))
                .OrderByDescending(i => i.InvoiceDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(i => MapToInvoiceResponse(i))
                .ToListAsync();

            return new InvoiceListResponse
            {
                Invoices = invoices,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public async Task<InvoiceListResponse> GetInvoicesByDateRangeAsync(DateTime dateFrom, DateTime dateTo, string status, int pageNumber, int pageSize, string sortBy, string sortOrder)
        {
            var query = _context.Invoices
                .Include(i => i.Patient)
                .Include(i => i.InvoiceItems)
                .Where(i => i.InvoiceDate >= dateFrom && i.InvoiceDate <= dateTo);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(i => i.Status == status);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var invoices = await _context.Invoices
                .Include(i => i.Patient)
                .Include(i => i.InvoiceItems)
                .Where(i => i.InvoiceDate >= dateFrom && i.InvoiceDate <= dateTo)
                .OrderByDescending(i => i.InvoiceDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(i => MapToInvoiceResponse(i))
                .ToListAsync();

            return new InvoiceListResponse
            {
                Invoices = invoices,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public async Task<string> GenerateInvoiceNumberAsync(string hospitalId)
        {
            var today = DateTime.Today;
            var prefix = "INV";
            var datePart = DateTime.Today.ToString("yyyyMMdd");

            // Get the last invoice number for today
            var lastInvoice = await _context.Invoices
                .Where(i => i.InvoiceNumber.StartsWith($"{prefix}{datePart}"))
                .OrderByDescending(i => i.InvoiceNumber)
                .Select(i => i.InvoiceNumber)
                .FirstOrDefaultAsync();

            int sequence = 1;
            if (!string.IsNullOrEmpty(lastInvoice))
            {
                var lastSequence = lastInvoice.Substring(lastInvoice.Length - 4);
                if (int.TryParse(lastSequence, out int lastSeq))
                {
                    sequence = lastSeq + 1;
                }
            }

            return $"{prefix}{datePart}{sequence:D4}";
        }

        public async Task<string> CreateInvoiceItemAsync(CreateInvoiceItemRequest request)
        {
            if (!Guid.TryParse(request.InvoiceId, out var invoiceGuid))
                throw new ArgumentException("Invalid invoice ID");

            var invoice = await _context.Invoices.FindAsync(Guid.Parse(request.InvoiceId));
            if (invoice == null)
                throw new ArgumentException("Invoice not found");

            var invoiceItem = new InvoiceItem
            {
                Id = Guid.NewGuid(),
                InvoiceId = Guid.Parse(request.InvoiceId),
                ItemType = request.ItemType,
                ItemId = request.ItemId,
                Description = request.Description,
                Quantity = request.Quantity,
                UnitPrice = request.UnitPrice,
                DiscountAmount = request.DiscountAmount,
                TaxAmount = request.TaxAmount,
                TotalAmount = request.TotalAmount
            };

            _context.InvoiceItems.Add(invoiceItem);
            await _context.SaveChangesAsync();

            // Update invoice totals
            var invoice = await _context.Invoices.FindAsync(Guid.Parse(request.InvoiceId));
            invoice.TotalAmount = invoice.InvoiceItems.Sum(i => i.TotalAmount);
            invoice.BalanceAmount = invoice.TotalAmount - invoice.PaidAmount;
            await _context.SaveChangesAsync();

            return invoiceItem.Id.ToString();
        }

        public async Task<bool> UpdateInvoiceItemAsync(UpdateInvoiceItemRequest request)
        {
            if (!Guid.TryParse(request.InvoiceItemId, out var invoiceItemGuid))
                return false;

            var invoiceItem = await _context.InvoiceItems.FindAsync(Guid.Parse(request.InvoiceItemId));
            if (invoiceItem == null)
                return false;

            if (request.Quantity.HasValue)
                invoiceItem.Quantity = request.Quantity.Value;

            if (request.UnitPrice.HasValue)
                invoiceItem.UnitPrice = request.UnitPrice.Value;

            if (request.DiscountAmount.HasValue)
                invoiceItem.DiscountAmount = request.DiscountAmount.Value;

            if (request.TaxAmount.HasValue)
                invoiceItem.TaxAmount = request.TaxAmount.Value;

            if (request.TotalAmount.HasValue)
                invoiceItem.TotalAmount = request.TotalAmount.Value;

            await _context.SaveChangesAsync();

            // Update invoice totals
            var invoice = await _context.Invoices.FindAsync(invoiceItem.InvoiceId);
            invoice.TotalAmount = invoice.InvoiceItems.Sum(i => i.TotalAmount);
            invoice.BalanceAmount = invoice.TotalAmount - invoice.PaidAmount;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteInvoiceItemAsync(string invoiceItemId)
        {
            if (!Guid.TryParse(invoiceItemId, out var invoiceItemGuid))
                return false;

            var invoiceItem = await _context.InvoiceItems.FindAsync(Guid.Parse(invoiceItemId));
            if (invoiceItem == null)
                return false;

            _context.InvoiceItems.Remove(invoiceItem);
            await _context.SaveChangesAsync();

            // Update invoice totals
            var invoice = await _context.Invoices
                .Include(i => i.InvoiceItems)
                .FirstOrDefaultAsync(i => i.Id == invoiceItem.InvoiceId);

            if (invoice != null)
            {
                invoice.TotalAmount = invoice.InvoiceItems.Sum(i => i.TotalAmount);
                invoice.BalanceAmount = invoice.TotalAmount - invoice.PaidAmount;
                await _context.SaveChangesAsync();
            }

            return true;
        }

        public async Task<bool> VoidInvoiceAsync(string invoiceId, string reason)
        {
            if (!Guid.TryParse(invoiceId, out var invoiceGuid))
                return false;

            var invoice = await _context.Invoices.FindAsync(Guid.Parse(invoiceId));
            if (invoice == null)
                return false;

            invoice.Status = "Voided";
            invoice.UpdatedAt = DateTime.UtcNow;
            invoice.UpdatedBy = Guid.Empty;

            // TODO: Add void reason to notes
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string> CreatePaymentAsync(CreatePaymentRequest request)
        {
            if (!Guid.TryParse(request.InvoiceId, out var invoiceGuid))
                throw new ArgumentException("Invalid invoice ID");

            var invoice = await _context.Invoices.FindAsync(Guid.Parse(request.InvoiceId));
            if (invoice == null)
                throw new ArgumentException("Invoice not found");

            var payment = new Payment
            {
                Id = Guid.NewGuid(),
                InvoiceId = Guid.Parse(request.InvoiceId),
                Amount = request.Amount,
                PaymentMode = request.PaymentMode,
                ReferenceNumber = request.ReferenceNumber,
                Notes = request.Notes,
                PaymentDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty,
                Status = "Completed"
            };

            _context.Payments.Add(payment);

            // Update invoice
            var invoice = await _context.Invoices.FindAsync(Guid.Parse(request.InvoiceId));
            invoice.PaidAmount += request.Amount;
            invoice.BalanceAmount = invoice.TotalAmount - invoice.PaidAmount;
            if (invoice.BalanceAmount <= 0)
                invoice.Status = "Paid";
            else if (invoice.PaidAmount > 0)
                invoice.Status = "Partial";

            invoice.UpdatedAt = DateTime.UtcNow;
            invoice.UpdatedBy = Guid.Empty;

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return payment.Id.ToString();
        }

        public async Task<bool> UpdatePaymentAsync(UpdatePaymentRequest request)
        {
            if (!Guid.TryParse(request.PaymentId, out var paymentGuid))
                return false;

            var payment = await _context.Payments.FindAsync(Guid.Parse(request.PaymentId));
            if (payment == null)
                return false;

            if (request.Amount.HasValue)
                payment.Amount = request.Amount.Value;

            if (!string.IsNullOrEmpty(request.PaymentMode))
                payment.PaymentMode = request.PaymentMode;

            if (!string.IsNullOrEmpty(request.ReferenceNumber))
                payment.ReferenceNumber = request.ReferenceNumber;

            if (!string.IsNullOrEmpty(request.Notes))
                payment.Notes = request.Notes;

            payment.UpdatedAt = DateTime.UtcNow;
            payment.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePaymentAsync(string paymentId)
        {
            if (!Guid.TryParse(paymentId, out var paymentGuid))
                return false;

            var payment = await _context.Payments.FindAsync(Guid.Parse(paymentId));
            if (payment == null)
                return false;

            // Soft delete
            payment.Status = "Cancelled";
            payment.UpdatedAt = DateTime.UtcNow;
            payment.UpdatedBy = Guid.Empty;

            await _context.SaveChangesAsync();

            // Update invoice
            var invoice = await _context.Invoices
                .Include(i => i.Payments)
                .FirstOrDefaultAsync(i => i.Id == payment.InvoiceId);

            if (invoice != null)
            {
                invoice.PaidAmount -= payment.Amount;
                invoice.BalanceAmount = invoice.TotalAmount - invoice.PaidAmount;
                if (invoice.BalanceAmount > 0)
                    invoice.Status = "Partial";
                else if (invoice.PaidAmount == 0)
                    invoice.Status = "Pending";

                invoice.UpdatedAt = DateTime.UtcNow;
                invoice.UpdatedBy = Guid.Empty;

                await _context.SaveChangesAsync();
            }

            return true;
        }

        public async Task<bool> RefundPaymentAsync(string paymentId, decimal amount, string reason)
        {
            if (!Guid.TryParse(paymentId, out var paymentGuid))
                return false;

            var payment = await _context.Payments.FindAsync(Guid.Parse(paymentId));
            if (payment == null)
                return false;

            var refund = new Refund
            {
                Id = Guid.NewGuid(),
                PaymentId = Guid.Parse(paymentId),
                Amount = amount,
                Reason = reason,
                RefundDate = DateTime.UtcNow,
                ProcessedBy = Guid.Empty,
                Status = "Processed"
            };

            _context.Refunds.Add(refund);

            // Update payment
            payment.Status = "Refunded";
            payment.UpdatedAt = DateTime.UtcNow;
            payment.UpdatedBy = Guid.Empty;

            // Update invoice
            var invoice = await _context.Invoices
                .Include(i => i.Payments)
                .FirstOrDefaultAsync(i => i.Id == payment.InvoiceId);

            if (invoice != null)
            {
                invoice.PaidAmount -= amount;
                invoice.BalanceAmount = invoice.TotalAmount - invoice.PaidAmount;
                if (invoice.BalanceAmount > 0)
                    invoice.Status = "Partial";
                else if (invoice.PaidAmount == 0)
                    invoice.Status = "Pending";

                invoice.UpdatedAt = DateTime.UtcNow;
                invoice.UpdatedBy = Guid.Empty;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PaymentResponse> GetPaymentByIdAsync(string paymentId)
        {
            if (!Guid.TryParse(paymentId, out var paymentGuid))
                return null;

            var payment = await _context.Payments
                .Include(p => p.Invoice)
                .FirstOrDefaultAsync(p => p.Id == Guid.Parse(paymentId));

            if (payment == null)
                return null;

            return MapToPaymentResponse(payment);
        }

        public async Task<PaymentListResponse> GetPaymentsByInvoiceAsync(string invoiceId)
        {
            if (!Guid.TryParse(invoiceId, out var invoiceGuid))
                return new PaymentListResponse();

            var payments = await _context.Payments
                .Where(p => p.InvoiceId == Guid.Parse(invoiceId))
                .OrderByDescending(p => p.PaymentDate)
                .Select(p => MapToPaymentResponse(p))
                .ToListAsync();

            return new PaymentListResponse
            {
                Payments = payments,
                TotalCount = payments.Count
            };
        }

        public async Task<PaymentListResponse> GetPaymentsByDateRangeAsync(DateTime dateFrom, DateTime dateTo, string paymentMode, int pageNumber, int pageSize, string sortBy, string sortOrder)
        {
            var query = _context.Payments
                .Include(p => p.Invoice)
                .Where(p => p.PaymentDate >= dateFrom && p.PaymentDate <= dateTo);

            if (!string.IsNullOrEmpty(paymentMode))
                query = query.Where(p => p.PaymentMode == paymentMode);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var payments = await query
                .OrderByDescending(p => p.PaymentDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => MapToPaymentResponse(p))
                .ToListAsync();

            return new PaymentListResponse
            {
                Payments = payments,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public async Task<CollectionSummaryResponse> GetCollectionSummaryAsync(DateTime? dateFrom, DateTime? dateTo)
        {
            var query = _context.Payments
                .Where(p => p.Status == "Completed");

            if (dateFrom.HasValue)
                query = query.Where(p => p.PaymentDate >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(p => p.PaymentDate <= dateTo.Value);

            var totalCollected = await query.SumAsync(p => p.Amount);
            var totalInvoiced = await _context.Invoices.SumAsync(i => i.TotalAmount);
            var totalOutstanding = await _context.Invoices
                .Where(i => i.Status != "Paid" && i.Status != "Cancelled" && i.Status != "Voided")
                .SumAsync(i => i.BalanceAmount);

            var today = DateTime.Today;
            var todayCollection = await _context.Payments
                .Where(p => p.PaymentDate.Date == today && p.Status == "Completed")
                .SumAsync(p => p.Amount);

            var todayOutstanding = await _context.Invoices
                .Where(i => i.InvoiceDate.Date == today && i.Status != "Paid" && i.Status != "Cancelled" && i.Status != "Voided")
                .SumAsync(i => i.BalanceAmount);

            var totalInvoices = await _context.Invoices.CountAsync();
            var paidInvoices = await _context.Invoices.CountAsync(i => i.Status == "Paid");
            var pendingInvoices = await _context.Invoices.CountAsync(i => i.Status == "Pending" || i.Status == "Partial");
            var overdueInvoices = await _context.Invoices.CountAsync(i => i.DueDate < DateTime.Today && i.Status != "Paid" && i.Status != "Cancelled" && i.Status != "Voided");

            return new CollectionSummaryResponse
            {
                TotalInvoiced = totalInvoiced,
                TotalCollected = totalCollected,
                TotalOutstanding = totalOutstanding,
                TodayCollection = todayCollection,
                TodayOutstanding = todayOutstanding,
                TotalInvoices = totalInvoices,
                PaidInvoices = paidInvoices,
                PendingInvoices = pendingInvoices,
                OverdueInvoices = overdueInvoices
            };
        }

        public async Task<DailyCollectionReportResponse> GetDailyCollectionReportAsync(DateTime reportDate)
        {
            var payments = await _context.Payments
                .Where(p => p.PaymentDate.Date == reportDate.Date && p.Status == "Completed")
                .ToListAsync();

            var totalInvoiced = await _context.Invoices
                .Where(i => i.InvoiceDate.Date == reportDate.Date)
                .SumAsync(i => i.TotalAmount);

            var totalCollected = payments.Sum(p => p.Amount);
            var totalRefunded = await _context.Refunds
                .Where(r => r.RefundDate.Date == reportDate.Date && r.Status == "Processed")
                .SumAsync(r => r.Amount);

            var netCollection = totalCollected - totalRefunded;

            var totalInvoices = await _context.Invoices.CountAsync(i => i.InvoiceDate.Date == reportDate.Date);
            var paidInvoices = await _context.Invoices.CountAsync(i => i.InvoiceDate.Date == reportDate.Date && i.Status == "Paid");
            var partialPaidInvoices = await _context.Invoices.CountAsync(i => i.InvoiceDate.Date == reportDate.Date && i.Status == "Partial");

            var paymentModeSummary = await _context.Payments
                .Where(p => p.PaymentDate.Date == reportDate.Date && p.Status == "Completed")
                .GroupBy(p => p.PaymentMode)
                .Select(g => new PaymentModeSummary
                {
                    PaymentMode = g.Key,
                    Amount = g.Sum(p => p.Amount),
                    Count = g.Count()
                })
                .ToListAsync();

            var departmentSummary = await _context.Invoices
                .Where(i => i.InvoiceDate.Date == reportDate.Date)
                .GroupBy(i => i.Department != null ? i.Department.Name : "Unknown")
                .Select(g => new DepartmentCollectionSummary
                {
                    Department = g.Key,
                    Amount = g.Sum(i => i.TotalAmount),
                    Count = g.Count()
                })
                .ToListAsync();

            return new DailyCollectionReportResponse
            {
                ReportDate = reportDate,
                TotalInvoiced = totalInvoiced,
                TotalCollected = totalCollected,
                TotalRefunded = totalRefunded,
                NetCollection = netCollection,
                TotalInvoices = totalInvoices,
                PaidInvoices = paidInvoices,
                PartialPaidInvoices = partialPaidInvoices,
                PaymentModeSummary = paymentModeSummary,
                DepartmentSummary = departmentSummary
            };
        }

        public async Task<OutstandingReportResponse> GetOutstandingReportAsync(DateTime? dateFrom, DateTime? dateTo, string status, int pageNumber, int pageSize)
        {
            var query = _context.Invoices
                .Where(i => i.Status != "Paid" && i.Status != "Cancelled" && i.Status != "Voided");

            if (dateFrom.HasValue)
                query = query.Where(i => i.InvoiceDate >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(i => i.InvoiceDate <= dateTo.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(i => i.Status == status);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var invoices = await query
                .Include(i => i.Patient)
                .OrderBy(i => i.InvoiceDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(i => new OutstandingInvoiceResponse
                {
                    InvoiceId = i.Id.ToString(),
                    InvoiceNumber = i.InvoiceNumber,
                    PatientName = i.Patient.FirstName + " " + i.Patient.LastName,
                    PatientUHID = i.Patient.UHID,
                    InvoiceDate = i.InvoiceDate,
                    DueDate = i.DueDate,
                    TotalAmount = i.TotalAmount,
                    PaidAmount = i.PaidAmount,
                    BalanceAmount = i.BalanceAmount,
                    DaysOverdue = i.DueDate < DateTime.Today ? (DateTime.Today - i.DueDate).Days : 0,
                    Status = i.Status
                })
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new OutstandingReportResponse
            {
                OutstandingInvoices = outstandingInvoices,
                TotalOutstanding = totalOutstanding,
                OverdueCount = overdueCount,
                PendingCount = pendingCount
            };
        }

        public async Task<AgingReportResponse> GetAgingReportAsync(DateTime asOfDate)
        {
            var invoices = await _context.Invoices
                .Where(i => i.Status != "Paid" && i.Status != "Cancelled" && i.Status != "Voided")
                .ToListAsync();

            var buckets = new List<AgingBucketResponse>
            {
                new AgingBucketResponse { BucketName = "Current (0-30 days)", Amount = 0, Count = 0 },
                new AgingBucketResponse { BucketName = "31-60 days", Amount = 0, Count = 0 },
                new AgingBucketResponse { BucketName = "61-90 days", Amount = 0, Count = 0 },
                new AgingBucketResponse { BucketName = "91-120 days", Amount = 0, Count = 0 },
                new AgingBucketResponse { BucketName = "120+ days", Amount = 0, Count = 0 }
            };

            foreach (var invoice in invoices)
            {
                var daysOverdue = (DateTime.Today - invoice.DueDate).Days;
                decimal balance = invoice.BalanceAmount;

                if (daysOverdue <= 30)
                {
                    buckets[0].Amount += balance;
                    buckets[0].Count++;
                }
                else if (daysOverdue <= 60)
                {
                    buckets[1].Amount += balance;
                    buckets[1].Count++;
                }
                else if (daysOverdue <= 90)
                {
                    buckets[2].Amount += balance;
                    buckets[2].Count++;
                }
                else if (daysOverdue <= 120)
                {
                    buckets[3].Amount += balance;
                    buckets[3].Count++;
                }
                else
                {
                    buckets[4].Amount += balance;
                    buckets[4].Count++;
                }
            }

            return new AgingReportResponse
            {
                AgingBuckets = buckets,
                TotalOutstanding = buckets.Sum(b => b.Amount)
            };
        }

        private InvoiceResponse MapToInvoiceResponse(Invoice invoice)
        {
            return new InvoiceResponse
            {
                Id = invoice.Id.ToString(),
                PatientId = invoice.PatientId.ToString(),
                PatientName = invoice.Patient != null ? $"{invoice.Patient.FirstName} {invoice.Patient.LastName}" : string.Empty,
                InvoiceNumber = invoice.InvoiceNumber,
                InvoiceDate = invoice.InvoiceDate,
                TotalAmount = invoice.TotalAmount,
                PaidAmount = invoice.PaidAmount,
                BalanceAmount = invoice.BalanceAmount,
                Status = invoice.Status,
                DueDate = invoice.DueDate,
                Notes = invoice.Notes,
                Items = invoice.InvoiceItems?.Select(i => new InvoiceItemResponse
                {
                    Id = i.Id.ToString(),
                    InvoiceId = i.InvoiceId.ToString(),
                    ItemType = i.ItemType,
                    ItemId = i.ItemId,
                    Description = i.Description,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    DiscountAmount = i.DiscountAmount,
                    TaxAmount = i.TaxAmount,
                    TotalAmount = i.TotalAmount
                }).ToList() ?? new List<InvoiceItemResponse>(),
                CreatedAt = invoice.CreatedAt,
                CreatedBy = invoice.CreatedBy.ToString(),
                UpdatedAt = invoice.UpdatedAt,
                UpdatedBy = invoice.UpdatedBy.ToString()
            };
        }

        private PaymentResponse MapToPaymentResponse(Payment payment)
        {
            return new PaymentResponse
            {
                Id = payment.Id.ToString(),
                InvoiceId = payment.InvoiceId.ToString(),
                InvoiceNumber = payment.Invoice?.InvoiceNumber ?? string.Empty,
                Amount = payment.Amount,
                PaymentMode = payment.PaymentMode,
                ReferenceNumber = payment.ReferenceNumber,
                ReceivedBy = payment.ReceivedBy,
                Notes = payment.Notes,
                PaymentDate = payment.PaymentDate,
                CreatedBy = payment.CreatedBy.ToString()
            };
        }
    }
}
