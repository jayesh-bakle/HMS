using Microsoft.AspNetCore.Mvc;
using MediCore.Application.Features.IPD.DTOs;
using MediCore.Application.Features.IPD.Interfaces;

namespace MediCore.Api.Controllers
{
    [ApiController]
    [Route("api/ipd/admissions")]
    public class AdmissionController : ControllerBase
    {
        private readonly IAdmissionService _admissionService;
        public AdmissionController(IAdmissionService admissionService) { _admissionService = admissionService; }

        [HttpPost]
        public async Task<IActionResult> CreateAdmission([FromBody] CreateAdmissionRequest request)
        {
            var result = await _admissionService.CreateAdmissionAsync(request);
            return CreatedAtAction(nameof(GetAdmissionById), new { id = result.Id }, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAdmissionById(string id)
        {
            var result = await _admissionService.GetAdmissionByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAdmission(string id, [FromBody] UpdateAdmissionRequest request)
        {
            var result = await _admissionService.UpdateAdmissionAsync(id, request);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdmission(string id)
        {
            var result = await _admissionService.DeleteAdmissionAsync(id);
            if (!result) return NotFound();
            return Ok(new { message = "Admission deleted successfully" });
        }

        [HttpGet]
        public async Task<IActionResult> GetAdmissions([FromQuery] string? status = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _admissionService.GetAdmissionsAsync(status, pageNumber, pageSize);
            return Ok(result);
        }
    }
}
