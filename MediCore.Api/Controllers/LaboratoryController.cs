using Microsoft.AspNetCore.Mvc;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;

namespace MediCore.Api.Controllers
{
    [ApiController]
    [Route("api/laboratory/orders")]
    public class LabOrderController : ControllerBase
    {
        private readonly ILabOrderService _labOrderService;
        public LabOrderController(ILabOrderService labOrderService) { _labOrderService = labOrderService; }

        [HttpPost]
        public async Task<IActionResult> CreateLabOrder([FromBody] CreateLabOrderRequest request)
        {
            var result = await _labOrderService.CreateLabOrderAsync(request);
            return CreatedAtAction(nameof(GetLabOrderById), new { id = result.Id }, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLabOrderById(string id)
        {
            var result = await _labOrderService.GetLabOrderByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLabOrder(string id)
        {
            var result = await _labOrderService.DeleteLabOrderAsync(id);
            if (!result) return NotFound();
            return Ok(new { message = "Lab order deleted successfully" });
        }

        [HttpGet]
        public async Task<IActionResult> GetLabOrders([FromQuery] string? status = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _labOrderService.GetLabOrdersAsync(status, pageNumber, pageSize);
            return Ok(result);
        }
    }
}
