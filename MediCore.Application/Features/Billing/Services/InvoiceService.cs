using MediCore.Application.Common.Interfaces;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IApplicationDbContext _context;
        public InvoiceService(IApplicationDbContext context) { _context = context; }

        public async Task<InvoiceResponse> CreateInvoiceAsync(CreateInvoiceRequest request)
        {
            var invoice = new Invoice
            {
                PatientId = Guid.Parse(request.PatientId),
                InvoiceNumber = request.InvoiceNumber,
                InvoiceDate = request.InvoiceDate,
                TotalAmount = request.TotalAmount,
                PaidAmount = request.PaidAmount,
                BalanceAmount = request.BalanceAmount,
                Status = request.Status,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.NewGuid()
            };
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();
            return await GetInvoiceByIdAsync(invoice.Id.ToString()) ?? throw new InvalidOperationException("Failed to create invoice");
        }

        public async Task<InvoiceResponse?> GetInvoiceByIdAsync(string invoiceId)
        {
            if (!Guid.TryParse(invoiceId, out var id)) return null;
            var inv = await _context.Invoices.Include(i => i.Patient).FirstOrDefaultAsync(i => i.Id == id);
            if (inv == null) return null;
            return MapToResponse(inv);
        }

        public async Task<InvoiceResponse?> UpdateInvoiceAsync(string invoiceId, UpdateInvoiceRequest request)
        {
            if (!Guid.TryParse(invoiceId, out var id)) return null;
            var inv = await _context.Invoices.FirstOrDefaultAsync(i => i.Id == id);
            if (inv == null) return null;
            inv.TotalAmount = request.TotalAmount;
            inv.PaidAmount = request.PaidAmount;
            inv.BalanceAmount = request.BalanceAmount;
            inv.Status = request.Status;
            inv.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return await GetInvoiceByIdAsync(invoiceId);
        }

        public async Task<bool> DeleteInvoiceAsync(string invoiceId)
        {
            if (!Guid.TryParse(invoiceId, out var id)) return false;
            var inv = await _context.Invoices.FirstOrDefaultAsync(i => i.Id == id);
            if (inv == null) return false;
            inv.Status = "Cancelled";
            inv.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<InvoiceListResponse> GetInvoicesAsync(InvoiceSearchRequest request)
        {
            var query = _context.Invoices.Include(i => i.Patient).AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
                query = query.Where(i => i.InvoiceNumber.Contains(request.SearchTerm));
            if (!string.IsNullOrWhiteSpace(request.PatientId) && Guid.TryParse(request.PatientId, out var pid))
                query = query.Where(i => i.PatientId == pid);
            if (!string.IsNullOrWhiteSpace(request.Status))
                query = query.Where(i => i.Status == request.Status);
            var total = await query.CountAsync();
            var items = await query.Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize).ToListAsync();
            return new InvoiceListResponse
            {
                Invoices = items.Select(MapToResponse).ToList(),
                TotalCount = total,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling((double)total / request.PageSize)
            };
        }

        public async Task<CollectionSummaryResponse> GetCollectionSummaryAsync()
        {
            var invoices = await _context.Invoices.ToListAsync();
            return new CollectionSummaryResponse
            {
                TotalInvoiced = invoices.Sum(i => i.TotalAmount),
                TotalCollected = invoices.Sum(i => i.PaidAmount),
                TotalOutstanding = invoices.Sum(i => i.BalanceAmount),
                TotalInvoices = invoices.Count,
                PaidInvoices = invoices.Count(i => i.Status == "Paid"),
                PendingInvoices = invoices.Count(i => i.Status == "Pending")
            };
        }

        private static InvoiceResponse MapToResponse(Invoice inv)
        {
            return new InvoiceResponse
            {
                Id = inv.Id.ToString(),
                PatientId = inv.PatientId.ToString(),
                PatientName = inv.Patient != null ? $"{inv.Patient.FirstName} {inv.Patient.LastName}" : string.Empty,
                InvoiceNumber = inv.InvoiceNumber,
                InvoiceDate = inv.InvoiceDate,
                TotalAmount = inv.TotalAmount,
                PaidAmount = inv.PaidAmount,
                BalanceAmount = inv.BalanceAmount,
                Status = inv.Status,
                Items = new(),
                CreatedAt = inv.CreatedAt,
                CreatedBy = inv.CreatedBy.ToString()
            };
        }
    }

    public class PaymentService : IPaymentService
    {
        private readonly IApplicationDbContext _context;
        public PaymentService(IApplicationDbContext context) { _context = context; }

        public async Task<PaymentResponse> CreatePaymentAsync(CreatePaymentRequest request)
        {
            var payment = new Payment
            {
                InvoiceId = Guid.Parse(request.InvoiceId),
                Amount = request.Amount,
                PaymentMode = request.PaymentMode,
                ReferenceNumber = request.ReferenceNumber,
                Notes = request.Notes,
                PaymentDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "system"
            };
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
            return new PaymentResponse
            {
                Id = payment.Id.ToString(),
                InvoiceId = payment.InvoiceId.ToString(),
                Amount = payment.Amount,
                PaymentMode = payment.PaymentMode,
                ReferenceNumber = payment.ReferenceNumber,
                Notes = payment.Notes,
                PaymentDate = payment.PaymentDate
            };
        }

        public async Task<PaymentListResponse> GetPaymentsAsync(PaymentSearchRequest request)
        {
            var query = _context.Payments.AsQueryable();
            var total = await query.CountAsync();
            var items = await query.Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize).ToListAsync();
            return new PaymentListResponse
            {
                Payments = items.Select(p => new PaymentResponse
                {
                    Id = p.Id.ToString(),
                    InvoiceId = p.InvoiceId.ToString(),
                    Amount = p.Amount,
                    PaymentMode = p.PaymentMode,
                    ReferenceNumber = p.ReferenceNumber,
                    Notes = p.Notes,
                    PaymentDate = p.PaymentDate
                }).ToList(),
                TotalCount = total,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling((double)total / request.PageSize)
            };
        }
    }
}
