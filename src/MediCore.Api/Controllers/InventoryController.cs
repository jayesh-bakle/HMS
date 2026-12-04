using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediCore.Application.Features.Inventory.DTOs;
using MediCore.Application.Features.Inventory.Interfaces;
using MediCore.Api.Controllers;

namespace MediCore.Api.Controllers
{
    [ApiController]
    [Route("api/inventory")]
    [Authorize]
    public class InventoryController : BaseController
    {
        private readonly IProductService _productService;
        private readonly IPurchaseOrderService _purchaseOrderService;
        private readonly IVendorService _vendorService;
        private readonly IStockService _stockService;

        public InventoryController(
            IProductService productService,
            IPurchaseOrderService purchaseOrderService,
            IVendorService vendorService,
            IStockService stockService)
        {
            _productService = productService;
            _purchaseOrderService = purchaseOrderService;
            _vendorService = vendorService;
            _stockService = stockService;
        }

        [HttpPost("products")]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request)
        {
            var productId = await _productService.CreateProductAsync(request);
            return CreatedAtAction(nameof(GetProductById), new { productId = productId }, new { productId, message = "Product created successfully" });
        }

        [HttpGet("products/{productId}")]
        public async Task<IActionResult> GetProductById(string productId)
        {
            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null)
                return NotFound();
            return Ok(product);
        }

        [HttpGet("products")]
        public async Task<IActionResult> GetProducts([FromQuery] ProductSearchRequest request)
        {
            var response = await _productService.GetProductListAsync(request);
            return Ok(response);
        }

        [HttpPut("products/{productId}")]
        public async Task<IActionResult> UpdateProduct(string productId, [FromBody] UpdateProductRequest request)
        {
            request.ProductId = productId;
            var result = await _productService.UpdateProductAsync(request);
            return result ? Ok(new { message = "Product updated successfully" }) : NotFound();
        }

        [HttpDelete("products/{productId}")]
        public async Task<IActionResult> DeleteProduct(string productId)
        {
            var result = await _productService.DeleteProductAsync(productId);
            return result ? Ok(new { message = "Product deleted successfully" }) : NotFound();
        }

        [HttpPost("purchase-orders")]
        public async Task<IActionResult> CreatePurchaseOrder([FromBody] CreatePurchaseOrderRequest request)
        {
            var poId = await _purchaseOrderService.CreatePurchaseOrderAsync(request);
            return CreatedAtAction(nameof(GetPurchaseOrderById), new { purchaseOrderId = poId }, new { purchaseOrderId = poId, message = "Purchase order created successfully" });
        }

        [HttpGet("purchase-orders/{purchaseOrderId}")]
        public async Task<IActionResult> GetPurchaseOrderById(string purchaseOrderId)
        {
            var po = await _purchaseOrderService.GetPurchaseOrderByIdAsync(purchaseOrderId);
            if (po == null)
                return NotFound();
            return Ok(po);
        }

        [HttpGet("purchase-orders")]
        public async Task<IActionResult> GetPurchaseOrders([FromQuery] PurchaseOrderSearchRequest request)
        {
            var response = await _purchaseOrderService.GetPurchaseOrderListAsync(request);
            return Ok(response);
        }

        [HttpPut("purchase-orders/{purchaseOrderId}")]
        public async Task<IActionResult> UpdatePurchaseOrder(string purchaseOrderId, [FromBody] UpdatePurchaseOrderRequest request)
        {
            request.PurchaseOrderId = purchaseOrderId;
            var result = await _purchaseOrderService.UpdatePurchaseOrderAsync(request);
            return result ? Ok(new { message = "Purchase order updated successfully" }) : NotFound();
        }

        [HttpPost("purchase-orders/{purchaseOrderId}/receive")]
        public async Task<IActionResult> ReceivePurchaseOrder(string purchaseOrderId, [FromBody] ReceivePurchaseOrderRequest request)
        {
            request.PurchaseOrderId = purchaseOrderId;
            var result = await _purchaseOrderService.ReceivePurchaseOrderAsync(request);
            return result ? Ok(new { message = "Purchase order received successfully" }) : NotFound();
        }

        [HttpPost("vendors")]
        public async Task<IActionResult> CreateVendor([FromBody] CreateVendorRequest request)
        {
            var vendorId = await _vendorService.CreateVendorAsync(request);
            return CreatedAtAction(nameof(GetVendorById), new { vendorId = vendorId }, new { vendorId, message = "Vendor created successfully" });
        }

        [HttpGet("vendors/{vendorId}")]
        public async Task<IActionResult> GetVendorById(string vendorId)
        {
            var vendor = await _vendorService.GetVendorByIdAsync(vendorId);
            if (vendor == null)
                return NotFound();
            return Ok(vendor);
        }

        [HttpGet("vendors")]
        public async Task<IActionResult> GetVendors([FromQuery] VendorSearchRequest request)
        {
            var response = await _vendorService.GetVendorListAsync(request);
            return Ok(response);
        }

        [HttpPut("vendors/{vendorId}")]
        public async Task<IActionResult> UpdateVendor(string vendorId, [FromBody] UpdateVendorRequest request)
        {
            request.VendorId = vendorId;
            var result = await _vendorService.UpdateVendorAsync(request);
            return result ? Ok(new { message = "Vendor updated successfully" }) : NotFound();
        }

        [HttpDelete("vendors/{vendorId}")]
        public async Task<IActionResult> DeleteVendor(string vendorId)
        {
            var result = await _vendorService.DeleteVendorAsync(vendorId);
            return result ? Ok(new { message = "Vendor deleted successfully" }) : NotFound();
        }

        [HttpPost("stock/adjustments")]
        public async Task<IActionResult> CreateStockAdjustment([FromBody] CreateStockAdjustmentRequest request)
        {
            var adjustmentId = await _stockService.CreateStockAdjustmentAsync(request);
            return CreatedAtAction(nameof(GetStockAdjustmentById), new { adjustmentId = adjustmentId }, new { adjustmentId, message = "Stock adjustment created successfully" });
        }

        [HttpPost("stock/transfers")]
        public async Task<IActionResult> CreateStockTransfer([FromBody] CreateStockTransferRequest request)
        {
            var transferId = await _stockService.CreateStockTransferAsync(request);
            return CreatedAtAction(nameof(GetStockTransferById), new { transferId = transferId }, new { transferId, message = "Stock transfer created successfully" });
        }

        [HttpPost("stock/transfers/{transferId}/receive")]
        public async Task<IActionResult> ReceiveStockTransfer(string transferId, [FromBody] int receivedQuantity)
        {
            var result = await _stockService.ReceiveStockTransferAsync(transferId, receivedQuantity);
            return result ? Ok(new { message = "Stock transfer received successfully" }) : NotFound();
        }

        [HttpPost("stock/adjustments")]
        public async Task<IActionResult> CreateStockAdjustment([FromBody] CreateStockAdjustmentRequest request)
        {
            var adjustmentId = await _stockService.CreateStockAdjustmentAsync(request);
            return CreatedAtAction(nameof(GetStockAdjustmentById), new { adjustmentId = adjustmentId }, new { adjustmentId, message = "Stock adjustment created successfully" });
        }

        [HttpPost("stock/transfers")]
        public async Task<IActionResult> CreateStockTransfer([FromBody] CreateStockTransferRequest request)
        {
            var transferId = await _stockService.CreateStockTransferAsync(request);
            return CreatedAtAction(nameof(GetStockTransferById), new { transferId = transferId }, new { transferId, message = "Stock transfer created successfully" });
        }

        [HttpPost("stock/transfers/{transferId}/receive")]
        public async Task<IActionResult> ReceiveStockTransfer(string transferId, [FromBody] int receivedQuantity)
        {
            var result = await _stockService.ReceiveStockTransferAsync(transferId, receivedQuantity);
            return result ? Ok(new { message = "Stock transfer received successfully" }) : NotFound();
        }

        [HttpPost("vendors")]
        public async Task<IActionResult> CreateVendor([FromBody] CreateVendorRequest request)
        {
            var vendorId = await _vendorService.CreateVendorAsync(request);
            return CreatedAtAction(nameof(GetVendorById), new { vendorId = vendorId }, new { vendorId, message = "Vendor created successfully" });
        }

        [HttpGet("vendors/{vendorId}")]
        public async Task<IActionResult> GetVendorById(string vendorId)
        {
            var vendor = await _vendorService.GetVendorByIdAsync(vendorId);
            if (vendor == null)
                return NotFound();
            return Ok(vendor);
        }

        [HttpGet("vendors")]
        public async Task<IActionResult> GetVendors([FromQuery] VendorSearchRequest request)
        {
            var response = await _vendorService.GetVendorListAsync(request);
            return Ok(response);
        }

        [HttpPut("vendors/{vendorId}")]
        public async Task<IActionResult> UpdateVendor(string vendorId, [FromBody] UpdateVendorRequest request)
        {
            request.VendorId = vendorId;
            var result = await _vendorService.UpdateVendorAsync(request);
            return result ? Ok(new { message = "Vendor updated successfully" }) : NotFound();
        }

        [HttpDelete("vendors/{vendorId}")]
        public async Task<IActionResult> DeleteVendor(string vendorId)
        {
            var result = await _vendorService.DeleteVendorAsync(vendorId);
            return result ? Ok(new { message = "Vendor deleted successfully" }) : NotFound();
        }

        [HttpGet("products/{productId}/stock")]
        public async Task<IActionResult> GetProductStock(string productId)
        {
            var stock = await _productService.GetCurrentStockAsync(productId);
            if (stock == null)
                return NotFound();
            return Ok(stock);
        }

        [HttpGet("products/low-stock")]
        public async Task<IActionResult> GetLowStockProducts()
        {
            var products = await _productService.GetLowStockProductsAsync();
            return Ok(products);
        }

        [HttpGet("stock/report")]
        public async Task<IActionResult> GetStockReport([FromQuery] StockReportRequest request)
        {
            var response = await _stockService.GetStockReportAsync(request);
            return Ok(response);
        }

        [HttpGet("stock/adjustments")]
        public async Task<IActionResult> GetStockAdjustments([FromQuery] StockAdjustmentSearchRequest request)
        {
            var response = await _stockService.GetStockAdjustmentListAsync(request);
            return Ok(response);
        }

        [HttpGet("stock/transfers")]
        public async Task<IActionResult> GetStockTransfers([FromQuery] StockTransferSearchRequest request)
        {
            var response = await _stockService.GetStockTransferListAsync(request);
            return Ok(response);
        }

        [HttpGet("vendors")]
        public async Task<IActionResult> GetVendors([FromQuery] VendorSearchRequest request)
        {
            var response = await _vendorService.GetVendorListAsync(request);
            return Ok(response);
        }

        [HttpPut("vendors/{vendorId}")]
        public async Task<IActionResult> UpdateVendor(string vendorId, [FromBody] UpdateVendorRequest request)
        {
            request.VendorId = vendorId;
            var result = await _vendorService.UpdateVendorAsync(request);
            return result ? Ok(new { message = "Vendor updated successfully" }) : NotFound();
        }

        [HttpDelete("vendors/{vendorId}")]
        public async Task<IActionResult> DeleteVendor(string vendorId)
        {
            var result = await _vendorService.DeleteVendorAsync(vendorId);
            return result ? Ok(new { message = "Vendor deleted successfully" }) : NotFound();
        }
    }
}
