using Microsoft.AspNetCore.Mvc;
using MediCore.Application.Features.Inventory.DTOs;
using MediCore.Application.Features.Inventory.Interfaces;

namespace MediCore.Api.Controllers
{
    [ApiController]
    [Route("api/inventory/products")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService) { _productService = productService; }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request)
        {
            var result = await _productService.CreateProductAsync(request);
            return CreatedAtAction(nameof(GetProductById), new { id = result.Id }, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(string id)
        {
            var result = await _productService.GetProductByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(string id, [FromBody] UpdateProductRequest request)
        {
            var result = await _productService.UpdateProductAsync(id, request);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            var result = await _productService.DeleteProductAsync(id);
            if (!result) return NotFound();
            return Ok(new { message = "Product deleted successfully" });
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] string? category = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _productService.GetProductsAsync(category, pageNumber, pageSize);
            return Ok(result);
        }
    }

    [ApiController]
    [Route("api/inventory/stock")]
    public class StockController : ControllerBase
    {
        private readonly IStockService _stockService;
        public StockController(IStockService stockService) { _stockService = stockService; }

        [HttpPost("adjust")]
        public async Task<IActionResult> CreateStockAdjustment([FromBody] CreateStockAdjustmentRequest request)
        {
            var result = await _stockService.CreateStockAdjustmentAsync(request);
            return Ok(result);
        }

        [HttpGet("levels")]
        public async Task<IActionResult> GetStockLevels()
        {
            var result = await _stockService.GetStockLevelsAsync();
            return Ok(result);
        }
    }
}
