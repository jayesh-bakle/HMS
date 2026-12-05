using Microsoft.AspNetCore.Mvc;
using MediCore.Application.Features.Radiology.DTOs;
using MediCore.Application.Features.Radiology.Interfaces;

namespace MediCore.Api.Controllers
{
    [ApiController]
    [Route("api/radiology/orders")]
    public class RadiologyOrderController : ControllerBase
    {
        private readonly IRadiologyOrderService _radiologyOrderService;
        public RadiologyOrderController(IRadiologyOrderService radiologyOrderService) { _radiologyOrderService = radiologyOrderService; }

        [HttpPost]
        public async Task<IActionResult> CreateRadiologyOrder([FromBody] CreateRadiologyOrderRequest request)
        {
            var result = await _radiologyOrderService.CreateRadiologyOrderAsync(request);
            return CreatedAtAction(nameof(GetRadiologyOrderById), new { id = result.Id }, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRadiologyOrderById(string id)
        {
            var result = await _radiologyOrderService.GetRadiologyOrderByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRadiologyOrder(string id)
        {
            var result = await _radiologyOrderService.DeleteRadiologyOrderAsync(id);
            if (!result) return NotFound();
            return Ok(new { message = "Radiology order deleted successfully" });
        }

        [HttpGet]
        public async Task<IActionResult> GetRadiologyOrders([FromQuery] string? status = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _radiologyOrderService.GetRadiologyOrdersAsync(status, pageNumber, pageSize);
            return Ok(result);
        }
    }
}
