using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Application.Features.Billing.DTOs
{
    public class CreateInvoiceRequest
    {
        [Required]
        public string PatientId { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string InvoiceNumber { get; set; } = string.Empty;

        public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;

        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal PaidAmount { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal BalanceAmount { get; set; } = 0;

        [MaxLength(50)]
        public string Status { get; set; } = "Pending";

        public DateTime? DueDate { get; set; }

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;

        public List<CreateInvoiceItemRequest> Items { get; set; } = new();
    }

    public class CreateInvoiceItemRequest
    {
        [Required]
        [MaxLength(50)]
        public string ItemType { get; set; } = string.Empty;

        [Required]
        public string ItemId { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;

        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal DiscountAmount { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal TaxAmount { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; } = 0;
    }

    public class UpdateInvoiceRequest
    {
        [Required]
        public string InvoiceId { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal PaidAmount { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal BalanceAmount { get; set; } = 0;

        [MaxLength(50)]
        public string Status { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;
    }

    public class CreatePaymentRequest
    {
        [Required]
        public string InvoiceId { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; } = 0;

        [Required]
        [MaxLength(50)]
        public string PaymentMode { get; set; } = string.Empty;

        [MaxLength(100)]
        public string ReferenceNumber { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;
    }

    public class UpdatePaymentRequest
    {
        [Required]
        public string PaymentId { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; } = 0;

        [MaxLength(50)]
        public string PaymentMode { get; set; } = string.Empty;

        [MaxLength(100)]
        public string ReferenceNumber { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;
    }

    public class InvoiceResponse
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public List<InvoiceItemResponse> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;
    }

    public class InvoiceItemResponse
    {
        public string Id { get; set; } = string.Empty;
        public string InvoiceId { get; set; } = string.Empty;
        public string ItemType { get; set; } = string.Empty;
        public string ItemId { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class InvoiceListResponse
    {
        public List<InvoiceResponse> Invoices { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class InvoiceSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime? InvoiceDateFrom { get; set; }
        public DateTime? InvoiceDateTo { get; set; }
        public string Status { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "InvoiceDate";
        public string SortOrder { get; set; } = "desc";
    }

    public class PaymentResponse
    {
        public string Id { get; set; } = string.Empty;
        public string InvoiceId { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string PaymentMode { get; set; } = string.Empty;
        public string ReferenceNumber { get; set; } = string.Empty;
        public string ReceivedBy { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public DateTime PaymentDate { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class PaymentListResponse
    {
        public List<PaymentResponse> Payments { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class PaymentSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string InvoiceId { get; set; } = string.Empty;
        public DateTime? PaymentDateFrom { get; set; }
        public DateTime? PaymentDateTo { get; set; }
        public string PaymentMode { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "PaymentDate";
        public string SortOrder { get; set; } = "desc";
    }

    public class CollectionSummaryResponse
    {
        public decimal TotalInvoiced { get; set; }
        public decimal TotalCollected { get; set; }
        public decimal TotalOutstanding { get; set; }
        public decimal TodayCollection { get; set; }
        public decimal TodayOutstanding { get; set; }
        public int TotalInvoices { get; set; }
        public int PaidInvoices { get; set; }
        public int PendingInvoices { get; set; }
        public int OverdueInvoices { get; set; }
    }

    public class DailyCollectionReportResponse
    {
        public DateTime ReportDate { get; set; }
        public decimal TotalInvoiced { get; set; }
        public decimal TotalCollected { get; set; }
        public decimal TotalRefunded { get; set; }
        public decimal NetCollection { get; set; }
        public int TotalInvoices { get; set; }
        public int PaidInvoices { get; set; }
        public int PartialPaidInvoices { get; set; }
        public List<PaymentModeSummary> PaymentModeSummary { get; set; } = new();
        public List<DepartmentCollectionSummary> DepartmentSummary { get; set; } = new();
    }

    public class PaymentModeSummary
    {
        public string PaymentMode { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int Count { get; set; }
    }

    public class DepartmentCollectionSummary
    {
        public string Department { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int Count { get; set; }
    }

    public class OutstandingReportResponse
    {
        public List<OutstandingInvoiceResponse> OutstandingInvoices { get; set; } = new();
        public decimal TotalOutstanding { get; set; }
        public int OverdueCount { get; set; }
        public int PendingCount { get; set; }
    }

    public class OutstandingInvoiceResponse
    {
        public string InvoiceId { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string PatientUHID { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceAmount { get; set; }
        public int DaysOverdue { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class AgingReportResponse
    {
        public List<AgingBucketResponse> AgingBuckets { get; set; } = new();
        public decimal TotalOutstanding { get; set; }
    }

    public class AgingBucketResponse
    {
        public string BucketName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int Count { get; set; }
    }
}
