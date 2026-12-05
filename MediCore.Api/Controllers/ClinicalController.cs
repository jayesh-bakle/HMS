using Microsoft.AspNetCore.Mvc;
using MediCore.Application.Features.Clinical.DTOs;
using MediCore.Application.Features.Clinical.Interfaces;

namespace MediCore.Api.Controllers
{
    [ApiController]
    [Route("api/clinical/notes")]
    public class ClinicalNoteController : ControllerBase
    {
        private readonly IClinicalNoteService _clinicalNoteService;
        public ClinicalNoteController(IClinicalNoteService clinicalNoteService) { _clinicalNoteService = clinicalNoteService; }

        [HttpPost]
        public async Task<IActionResult> CreateClinicalNote([FromBody] CreateClinicalNoteRequest request)
        {
            var result = await _clinicalNoteService.CreateClinicalNoteAsync(request);
            return CreatedAtAction(nameof(GetClinicalNoteById), new { id = result.Id }, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetClinicalNoteById(string id)
        {
            var result = await _clinicalNoteService.GetClinicalNoteByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClinicalNote(string id, [FromBody] UpdateClinicalNoteRequest request)
        {
            var result = await _clinicalNoteService.UpdateClinicalNoteAsync(id, request);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClinicalNote(string id)
        {
            var result = await _clinicalNoteService.DeleteClinicalNoteAsync(id);
            if (!result) return NotFound();
            return Ok(new { message = "Clinical note deleted successfully" });
        }

        [HttpGet]
        public async Task<IActionResult> GetClinicalNotes([FromQuery] ClinicalNoteSearchRequest request)
        {
            var result = await _clinicalNoteService.GetClinicalNotesAsync(request);
            return Ok(result);
        }

        [HttpPost("amendments")]
        public async Task<IActionResult> CreateClinicalAmendment([FromBody] CreateClinicalAmendmentRequest request)
        {
            var result = await _clinicalNoteService.CreateClinicalAmendmentAsync(request);
            return Ok(result);
        }
    }
}
