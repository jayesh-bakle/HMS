using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediCore.Application.Features.Clinical.DTOs;
using MediCore.Application.Features.Clinical.Interfaces;
using MediCore.Api.Controllers;

namespace MediCore.Api.Controllers
{
    [ApiController]
    [Route("api/clinical")]
    [Authorize]
    public class ClinicalController : BaseController
    {
        private readonly IClinicalService _clinicalService;

        public ClinicalController(IClinicalService clinicalService)
        {
            _clinicalService = clinicalService;
        }

        [HttpPost("notes")]
        public async Task<IActionResult> CreateClinicalNote([FromBody] CreateClinicalNoteRequest request)
        {
            var clinicalNoteId = await _clinicalService.CreateClinicalNoteAsync(request);
            return CreatedAtAction(nameof(GetClinicalNoteById), new { clinicalNoteId = clinicalNoteId }, new { clinicalNoteId, message = "Clinical note created successfully" });
        }

        [HttpGet("notes/{clinicalNoteId}")]
        public async Task<IActionResult> GetClinicalNoteById(string clinicalNoteId)
        {
            var note = await _clinicalService.GetClinicalNoteByIdAsync(clinicalNoteId);
            if (note == null)
                return NotFound();
            return Ok(note);
        }

        [HttpPut("notes/{clinicalNoteId}")]
        public async Task<IActionResult> UpdateClinicalNote(string clinicalNoteId, [FromBody] UpdateClinicalNoteRequest request)
        {
            request.ClinicalNoteId = clinicalNoteId;
            var result = await _clinicalService.UpdateClinicalNoteAsync(request);
            return result ? Ok(new { message = "Clinical note updated successfully" }) : NotFound();
        }

        [HttpDelete("notes/{clinicalNoteId}")]
        public async Task<IActionResult> DeleteClinicalNote(string clinicalNoteId)
        {
            var result = await _clinicalService.DeleteClinicalNoteAsync(clinicalNoteId);
            return result ? Ok(new { message = "Clinical note deleted successfully" }) : NotFound();
        }

        [HttpGet("notes")]
        public async Task<IActionResult> GetClinicalNotes([FromQuery] GetClinicalNotesByPatientQuery request)
        {
            var response = await _clinicalService.GetClinicalNotesByPatientAsync(request);
            return Ok(response);
        }

        [HttpGet("notes/doctor/{doctorId}")]
        public async Task<IActionResult> GetClinicalNotesByDoctor(string doctorId, [FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo, [FromQuery] string status)
        {
            var response = await _clinicalService.GetClinicalNotesByDoctorAsync(doctorId, dateFrom, dateTo, status);
            return Ok(response);
        }

        [HttpGet("notes/search")]
        public async Task<IActionResult> SearchClinicalNotes([FromQuery] SearchClinicalNotesQuery request)
        {
            var response = await _clinicalService.SearchClinicalNotesAsync(request);
            return Ok(response);
        }

        [HttpPost("notes/{clinicalNoteId}/amendments")]
        public async Task<IActionResult> CreateAmendment(string clinicalNoteId, [FromBody] CreateClinicalAmendmentRequest request)
        {
            request.OriginalClinicalNoteId = clinicalNoteId;
            var amendmentId = await _clinicalService.CreateClinicalAmendmentAsync(request);
            return CreatedAtAction(nameof(GetClinicalAmendmentById), new { amendmentId = amendmentId }, new { amendmentId, message = "Clinical amendment created successfully" });
        }

        [HttpPut("amendments/{amendmentId}/approve")]
        public async Task<IActionResult> ApproveAmendment(string amendmentId, [FromBody] ApproveClinicalAmendmentRequest request)
        {
            request.AmendmentId = amendmentId;
            var result = await _clinicalService.ApproveClinicalAmendmentAsync(request);
            return result ? Ok(new { message = "Amendment approved successfully" }) : NotFound();
        }

        [HttpPut("amendments/{amendmentId}/reject")]
        public async Task<IActionResult> RejectAmendment(string amendmentId, [FromBody] RejectClinicalAmendmentRequest request)
        {
            request.AmendmentId = amendmentId;
            var result = await _clinicalService.RejectClinicalAmendmentAsync(request);
            return result ? Ok(new { message = "Amendment rejected successfully" }) : NotFound();
        }

        [HttpGet("notes/{clinicalNoteId}/amendments")]
        public async Task<IActionResult> GetClinicalAmendments(string clinicalNoteId, [FromQuery] string status)
        {
            var response = await _clinicalService.GetClinicalAmendmentsAsync(clinicalNoteId, status);
            return Ok(response);
        }

        // Prescription endpoints
        [HttpPost("prescriptions")]
        public async Task<IActionResult> CreatePrescription([FromBody] CreatePrescriptionRequest request)
        {
            var prescriptionId = await _clinicalService.CreatePrescriptionAsync(request);
            return CreatedAtAction(nameof(GetPrescriptionById), new { prescriptionId = prescriptionId }, new { prescriptionId, message = "Prescription created successfully" });
        }

        [HttpGet("prescriptions/{prescriptionId}")]
        public async Task<IActionResult> GetPrescriptionById(string prescriptionId)
        {
            var prescription = await _clinicalService.GetPrescriptionByIdAsync(prescriptionId);
            if (prescription == null)
                return NotFound();
            return Ok(prescription);
        }

        [HttpPut("prescriptions/{prescriptionId}")]
        public async Task<IActionResult> UpdatePrescription(string prescriptionId, [FromBody] UpdatePrescriptionRequest request)
        {
            request.PrescriptionId = prescriptionId;
            var result = await _clinicalService.UpdatePrescriptionAsync(request);
            return result ? Ok(new { message = "Prescription updated successfully" }) : NotFound();
        }

        [HttpGet("prescriptions/patient/{patientId}")]
        public async Task<IActionResult> GetPrescriptionsByPatient(string patientId, [FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo, [FromQuery] string status)
        {
            var response = await _clinicalService.GetPrescriptionsByPatientAsync(patientId, dateFrom, dateTo, status);
            return Ok(response);
        }

        [HttpGet("prescriptions/doctor/{doctorId}")]
        public async Task<IActionResult> GetPrescriptionsByDoctor(string doctorId, [FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo, [FromQuery] string status)
        {
            var response = await _clinicalService.GetPrescriptionsByDoctorAsync(doctorId, dateFrom, dateTo, status);
            return Ok(response);
        }

        // Clinical Amendment endpoints
        [HttpPost("amendments")]
        public async Task<IActionResult> CreateAmendment([FromBody] CreateClinicalAmendmentRequest request)
        {
            var amendmentId = await _clinicalService.CreateClinicalAmendmentAsync(request);
            return CreatedAtAction(nameof(GetClinicalAmendmentById), new { amendmentId = amendmentId }, new { amendmentId, message = "Clinical amendment created successfully" });
        }

        [HttpGet("amendments/{amendmentId}")]
        public async Task<IActionResult> GetClinicalAmendmentById(string amendmentId)
        {
            var amendment = await _clinicalService.GetClinicalAmendmentByIdAsync(amendmentId);
            if (amendment == null)
                return NotFound();
            return Ok(amendment);
        }

        [HttpPut("amendments/{amendmentId}/approve")]
        public async Task<IActionResult> ApproveAmendment(string amendmentId, [FromBody] ApproveClinicalAmendmentRequest request)
        {
            request.AmendmentId = amendmentId;
            var result = await _clinicalService.ApproveClinicalAmendmentAsync(request);
            return result ? Ok(new { message = "Amendment approved successfully" }) : NotFound();
        }

        [HttpPut("amendments/{amendmentId}/reject")]
        public async Task<IActionResult> RejectAmendment(string amendmentId, [FromBody] RejectClinicalAmendmentRequest request)
        {
            request.AmendmentId = amendmentId;
            var result = await _clinicalService.RejectClinicalAmendmentAsync(request);
            return result ? Ok(new { message = "Amendment rejected successfully" }) : NotFound();
        }

        [HttpGet("notes/{clinicalNoteId}/amendments")]
        public async Task<IActionResult> GetClinicalAmendments(string clinicalNoteId, [FromQuery] string status)
        {
            var response = await _clinicalService.GetClinicalAmendmentsByNoteAsync(clinicalNoteId, status);
            return Ok(response);
        }
    }
}
