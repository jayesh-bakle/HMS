using Microsoft.AspNetCore.Mvc;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;

namespace MediCore.Api.Controllers
{
    [ApiController]
    [Route("api/billing/invoices")]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;
        public InvoiceController(IInvoiceService invoiceService) { _invoiceService = invoiceService; }

        [HttpPost]
        public async Task<IActionResult> CreateInvoice([FromBody] CreateInvoiceRequest request)
        {
            var result = await _invoiceService.CreateInvoiceAsync(request);
            return CreatedAtAction(nameof(GetInvoiceById), new { id = result.Id }, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetInvoiceById(string id)
        {
            var result = await _invoiceService.GetInvoiceByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInvoice(string id, [FromBody] UpdateInvoiceRequest request)
        {
            var result = await _invoiceService.UpdateInvoiceAsync(id, request);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvoice(string id)
        {
            var result = await _invoiceService.DeleteInvoiceAsync(id);
            if (!result) return NotFound();
            return Ok(new { message = "Invoice deleted successfully" });
        }

        [HttpGet]
        public async Task<IActionResult> GetInvoices([FromQuery] InvoiceSearchRequest request)
        {
            var result = await _invoiceService.GetInvoicesAsync(request);
            return Ok(result);
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetCollectionSummary()
        {
            var result = await _invoiceService.GetCollectionSummaryAsync();
            return Ok(result);
        }
    }

    [ApiController]
    [Route("api/billing/payments")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        public PaymentController(IPaymentService paymentService) { _paymentService = paymentService; }

        [HttpPost]
        public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentRequest request)
        {
            var result = await _paymentService.CreatePaymentAsync(request);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetPayments([FromQuery] Billing.DTOs.PaymentSearchRequest request)
        {
            var result = await _paymentService.GetPaymentsAsync(request);
            return Ok(result);
        }
    }
}
