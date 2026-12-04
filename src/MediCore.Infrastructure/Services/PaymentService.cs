using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IApplicationDbContext _context;

        public PaymentService(IApplicationDbContext context)
        {
            _context = context;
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

            _context.Refunds.Add(refund);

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

            return new CollectionSummaryResponse
            {
                TotalInvoiced = totalInvoiced,
                TotalCollected = totalCollected,
                TotalOutstanding = totalOutstanding,
                TodayCollection = todayCollection,
                TodayOutstanding = todayOutstanding,
                TotalInvoices = await _context.Invoices.CountAsync(),
                PaidInvoices = await _context.Invoices.CountAsync(i => i.Status == "Paid"),
                PendingInvoices = await _context.Invoices.CountAsync(i => i.Status == "Pending" || i.Status == "Partial"),
                OverdueInvoices = await _context.Invoices.CountAsync(i => i.DueDate < DateTime.Today && i.Status != "Paid" && i.Status != "Cancelled" && i.Status != "Voided")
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
