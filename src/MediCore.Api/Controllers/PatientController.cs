using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediCore.Application.Features.PatientRegistration.DTOs;
using MediCore.Application.Features.PatientRegistration.Interfaces;
using MediCore.Api.Controllers;

namespace MediCore.Api.Controllers
{
    [ApiController]
    [Route("api/patients")]
    [Authorize]
    public class PatientController : BaseController
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePatient([FromBody] CreatePatientRequest request)
        {
            var uhid = await _patientService.CreatePatientAsync(request);
            return CreatedAtAction(nameof(GetPatientByUHID), new { uhid = uhid }, new { uhid, message = "Patient created successfully" });
        }

        [HttpGet("{uhid}")]
        public async Task<IActionResult> GetPatientByUHID(string uhid)
        {
            var patient = await _patientService.GetPatientByUHIDAsync(uhid);
            if (patient == null)
                return NotFound();
            return Ok(patient);
        }

        [HttpGet("{patientId}")]
        public async Task<IActionResult> GetPatientById(string patientId)
        {
            var patient = await _patientService.GetPatientByIdAsync(patientId);
            if (patient == null)
                return NotFound();
            return Ok(patient);
        }

        [HttpPut("{patientId}")]
        public async Task<IActionResult> UpdatePatient(string patientId, [FromBody] UpdatePatientRequest request)
        {
            request.PatientId = patientId;
            var result = await _patientService.UpdatePatientAsync(request);
            return result ? Ok(new { message = "Patient updated successfully" }) : NotFound();
        }

        [HttpDelete("{patientId}")]
        public async Task<IActionResult> DeletePatient(string patientId)
        {
            var result = await _patientService.DeletePatientAsync(patientId);
            return result ? Ok(new { message = "Patient deleted successfully" }) : NotFound();
        }

        [HttpGet]
        public async Task<IActionResult> GetPatients([FromQuery] PatientSearchRequest request)
        {
            var response = await _patientService.GetPatientListAsync(request);
            return Ok(response);
        }

        [HttpPost("search")]
        public async Task<IActionResult> SearchPatients([FromBody] PatientSearchRequest request)
        {
            var response = await _patientService.SearchPatientsAsync(request);
            return Ok(response);
        }

        [HttpGet("{patientId}/detail")]
        public async Task<IActionResult> GetPatientDetail(string patientId)
        {
            var patient = await _patientService.GetPatientDetailAsync(patientId);
            if (patient == null)
                return NotFound();
            return Ok(patient);
        }

        [HttpGet("{patientId}/visits")]
        public async Task<IActionResult> GetPatientVisits(string patientId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var visits = await _patientService.GetPatientVisitsAsync(patientId, pageNumber, pageSize);
            return Ok(visits);
        }

        [HttpGet("{patientId}/allergies")]
        public async Task<IActionResult> GetPatientAllergies(string patientId)
        {
            var allergies = await _patientService.GetPatientAllergiesAsync(patientId);
            return Ok(allergies);
        }

        [HttpGet("{patientId}/medications")]
        public async Task<IActionResult> GetPatientMedications(string patientId)
        {
            var medications = await _patientService.GetPatientMedicationsAsync(patientId);
            return Ok(medications);
        }

        [HttpGet("{patientId}/conditions")]
        public async Task<IActionResult> GetPatientConditions(string patientId)
        {
            var conditions = await _patientService.GetPatientConditionsAsync(patientId);
            return Ok(conditions);
        }

        [HttpPost("generate-uhid")]
        public async Task<IActionResult> GenerateUHID([FromBody] GenerateUHIDRequest request)
        {
            var uhid = await _patientService.GenerateUHIDAsync(request.HospitalId);
            return Ok(new { uhid, message = "UHID generated successfully" });
        }

        [HttpPost("merge")]
        public async Task<IActionResult> MergePatients([FromBody] MergePatientRecordsRequest request)
        {
            var result = await _patientService.MergePatientRecordsAsync(request.SourcePatientId, request.TargetPatientId);
            return result ? Ok(new { message = "Patient records merged successfully" }) : BadRequest(new { message = "Failed to merge patient records" });
        }
    }
}
