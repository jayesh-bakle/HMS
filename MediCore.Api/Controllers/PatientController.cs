using Microsoft.AspNetCore.Mvc;
using MediCore.Application.Features.PatientRegistration.Interfaces;
using MediCore.Domain.Entities;

namespace MediCore.Api.Controllers
{
    [ApiController]
    [Route("api/patients")]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePatient([FromBody] CreatePatientRequest request)
        {
            var uhid = await _patientService.CreatePatientAsync(request.FirstName, request.LastName, request.PhoneNumber, request.Email, request.UHID);
            return Ok(new { uhid, message = "Patient created successfully" });
        }

        [HttpGet("by-uhid/{uhid}")]
        public async Task<IActionResult> GetPatientByUHID(string uhid)
        {
            var patient = await _patientService.GetPatientByUHIDAsync(uhid);
            if (patient == null) return NotFound();
            return Ok(ToDto(patient));
        }

        [HttpGet("{patientId}")]
        public async Task<IActionResult> GetPatientById(string patientId)
        {
            var patient = await _patientService.GetPatientByIdAsync(patientId);
            if (patient == null) return NotFound();
            return Ok(ToDto(patient));
        }

        [HttpPut("{patientId}")]
        public async Task<IActionResult> UpdatePatient(string patientId, [FromBody] UpdatePatientRequest request)
        {
            var result = await _patientService.UpdatePatientAsync(patientId, request.FirstName, request.LastName, request.PhoneNumber, request.Email);
            if (!result) return NotFound();
            return Ok(new { message = "Patient updated successfully" });
        }

        [HttpDelete("{patientId}")]
        public async Task<IActionResult> DeletePatient(string patientId)
        {
            var result = await _patientService.DeletePatientAsync(patientId);
            if (!result) return NotFound();
            return Ok(new { message = "Patient deleted successfully" });
        }

        [HttpGet]
        public async Task<IActionResult> GetPatients()
        {
            try
            {
                var patients = await _patientService.GetPatientListAsync();
                return Ok(patients.Select(ToDto));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message, inner = ex.InnerException?.Message });
            }
        }

        private static PatientDto ToDto(Patient p)
        {
            return new PatientDto
            {
                Id = p.Id.ToString(),
                UHID = p.UHID,
                FirstName = p.FirstName,
                LastName = p.LastName,
                MobileNumber = p.MobileNumber,
                Email = p.Email,
                Status = p.Status
            };
        }
    }

    public class PatientDto
    {
        public string Id { get; set; } = string.Empty;
        public string UHID { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class CreatePatientRequest
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string UHID { get; set; } = string.Empty;
    }

    public class UpdatePatientRequest
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
