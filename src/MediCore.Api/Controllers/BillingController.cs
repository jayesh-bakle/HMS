using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using MediCore.Api.Controllers;

namespace MediCore.Api.Controllers
{
    [ApiController]
    [Route("api/billing")]
    [Authorize]
    public class BillingController : BaseController
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IPaymentService _paymentService;
        private readonly ICollectionService _collectionService;

        public BillingController(
            IInvoiceService invoiceService,
            IPaymentService paymentService,
            ICollectionService collectionService)
        {
            _invoiceService = invoiceService;
            _paymentService = paymentService;
            _collectionService = collectionService;
        }

        [HttpPost("invoices")]
        public async Task<IActionResult> CreateInvoice([FromBody] CreateInvoiceRequest request)
        {
            var invoiceId = await _invoiceService.CreateInvoiceAsync(request);
            return CreatedAtAction(nameof(GetInvoiceById), new { invoiceId = invoiceId }, new { invoiceId, message = "Invoice created successfully" });
        }

        [HttpGet("invoices/{invoiceId}")]
        public async Task<IActionResult> GetInvoiceById(string invoiceId)
        {
            var invoice = await _invoiceService.GetInvoiceByIdAsync(invoiceId);
            if (invoice == null)
                return NotFound();
            return Ok(invoice);
        }

        [HttpPut("invoices/{invoiceId}")]
        public async Task<IActionResult> UpdateInvoice(string invoiceId, [FromBody] UpdateInvoiceRequest request)
        {
            request.InvoiceId = invoiceId;
            var result = await _invoiceService.UpdateInvoiceAsync(request);
            return result ? Ok(new { message = "Invoice updated successfully" }) : NotFound();
        }

        [HttpDelete("invoices/{invoiceId}")]
        public async Task<IActionResult> DeleteInvoice(string invoiceId)
        {
            var result = await _invoiceService.DeleteInvoiceAsync(invoiceId);
            return result ? Ok(new { message = "Invoice deleted successfully" }) : NotFound();
        }

        [HttpPost("invoices/{invoiceId}/void")]
        public async Task<IActionResult> VoidInvoice(string invoiceId, [FromBody] VoidInvoiceRequest request)
        {
            request.InvoiceId = invoiceId;
            var result = await _invoiceService.VoidInvoiceAsync(request);
            return result ? Ok(new { message = "Invoice voided successfully" }) : NotFound();
        }

        [HttpGet("invoices")]
        public async Task<IActionResult> GetInvoices([FromQuery] InvoiceListRequest request)
        {
            var response = await _invoiceService.GetInvoiceListAsync(request);
            return Ok(response);
        }

        [HttpGet("invoices/patient/{patientId}")]
        public async Task<IActionResult> GetInvoicesByPatient(string patientId, [FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo, [FromQuery] string status)
        {
            var response = await _invoiceService.GetInvoicesByPatientAsync(patientId, dateFrom, dateTo, status);
            return Ok(response);
        }

        [HttpGet("invoices/date-range")]
        public async Task<IActionResult> GetInvoicesByDateRange([FromQuery] GetInvoicesByDateRangeRequest request)
        {
            var response = await _invoiceService.GetInvoicesByDateRangeAsync(request);
            return Ok(response);
        }

        [HttpPost("invoices/{invoiceId}/items")]
        public async Task<IActionResult> CreateInvoiceItem(string invoiceId, [FromBody] CreateInvoiceItemRequest request)
        {
            request.InvoiceId = invoiceId;
            var itemId = await _invoiceService.CreateInvoiceItemAsync(request);
            return CreatedAtAction(nameof(GetInvoiceById), new { invoiceId = invoiceId }, new { itemId, message = "Invoice item added successfully" });
        }

        [HttpPut("items/{invoiceItemId}")]
        public async Task<IActionResult> UpdateInvoiceItem(string invoiceItemId, [FromBody] UpdateInvoiceItemRequest request)
        {
            request.InvoiceItemId = invoiceItemId;
            var result = await _invoiceService.UpdateInvoiceItemAsync(request);
            return result ? Ok(new { message = "Invoice item updated successfully" }) : NotFound();
        }

        [HttpDelete("items/{invoiceItemId}")]
        public async Task<IActionResult> DeleteInvoiceItem(string invoiceItemId)
        {
            var result = await _invoiceService.DeleteInvoiceItemAsync(invoiceItemId);
            return result ? Ok(new { message = "Invoice item deleted successfully" }) : NotFound();
        }

        [HttpPost("invoices/{invoiceId}/void")]
        public async Task<IActionResult> VoidInvoice(string invoiceId, [FromBody] VoidInvoiceRequest request)
        {
            request.InvoiceId = invoiceId;
            var result = await _invoiceService.VoidInvoiceAsync(request);
            return result ? Ok(new { message = "Invoice voided successfully" }) : NotFound();
        }

        // Payment endpoints
        [HttpPost("payments")]
        public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentRequest request)
        {
            var paymentId = await _paymentService.CreatePaymentAsync(request);
            return CreatedAtAction(nameof(GetPaymentById), new { paymentId = paymentId }, new { paymentId, message = "Payment recorded successfully" });
        }

        [HttpGet("payments/{paymentId}")]
        public async Task<IActionResult> GetPaymentById(string paymentId)
        {
            var payment = await _paymentService.GetPaymentByIdAsync(paymentId);
            if (payment == null)
                return NotFound();
            return Ok(payment);
        }

        [HttpPut("payments/{paymentId}")]
        public async Task<IActionResult> UpdatePayment(string paymentId, [FromBody] UpdatePaymentRequest request)
        {
            request.PaymentId = paymentId;
            var result = await _paymentService.UpdatePaymentAsync(request);
            return result ? Ok(new { message = "Payment updated successfully" }) : NotFound();
        }

        [HttpDelete("payments/{paymentId}")]
        public async Task<IActionResult> DeletePayment(string paymentId)
        {
            var result = await _paymentService.DeletePaymentAsync(paymentId);
            return result ? Ok(new { message = "Payment deleted successfully" }) : NotFound();
        }

        [HttpPost("payments/{paymentId}/refund")]
        public async Task<IActionResult> RefundPayment(string paymentId, [FromBody] RefundPaymentRequest request)
        {
            request.PaymentId = paymentId;
            var result = await _paymentService.RefundPaymentAsync(request);
            return result ? Ok(new { message = "Refund processed successfully" }) : NotFound();
        }

        [HttpGet("payments/invoice/{invoiceId}")]
        public async Task<IActionResult> GetPaymentsByInvoice(string invoiceId)
        {
            var response = await _paymentService.GetPaymentsByInvoiceAsync(invoiceId);
            return Ok(response);
        }

        [HttpGet("payments")]
        public async Task<IActionResult> GetPayments([FromQuery] GetPaymentsByDateRangeRequest request)
        {
            var response = await _paymentService.GetPaymentsByDateRangeAsync(request);
            return Ok(response);
        }

        // Collection reports
        [HttpGet("collections/summary")]
        public async Task<IActionResult> GetCollectionSummary([FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo)
        {
            var response = await _collectionService.GetCollectionSummaryAsync(dateFrom, dateTo);
            return Ok(response);
        }

        [HttpGet("collections/daily")]
        public async Task<IActionResult> GetDailyCollectionReport([FromQuery] DateTime reportDate)
        {
            var response = await _collectionService.GetDailyCollectionReportAsync(reportDate);
            return Ok(response);
        }

        [HttpGet("collections/outstanding")]
        public async Task<IActionResult> GetOutstandingReport([FromQuery] OutstandingReportRequest request)
        {
            var response = await _collectionService.GetOutstandingReportAsync(request);
            return Ok(response);
        }

        [HttpGet("collections/aging")]
        public async Task<IActionResult> GetAgingReport([FromQuery] DateTime asOfDate)
        {
            var response = await _collectionService.GetAgingReportAsync(asOfDate);
            return Ok(response);
        }

        [HttpGet("collections/report")]
        public async Task<IActionResult> GetCollectionReport([FromQuery] DateTime dateFrom, [FromQuery] DateTime dateTo)
        {
            var response = await _collectionService.GetCollectionReportAsync(dateFrom, dateTo);
            return Ok(response);
        }
    }
}
