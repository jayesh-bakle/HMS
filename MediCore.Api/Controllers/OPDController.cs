using Microsoft.AspNetCore.Mvc;
using MediCore.Application.Features.OPD.DTOs;
using MediCore.Application.Features.OPD.Interfaces;

namespace MediCore.Api.Controllers
{
    [ApiController]
    [Route("api/opd/appointments")]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        public AppointmentController(IAppointmentService appointmentService) { _appointmentService = appointmentService; }

        [HttpPost]
        public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentRequest request)
        {
            var result = await _appointmentService.CreateAppointmentAsync(request);
            return CreatedAtAction(nameof(GetAppointmentById), new { id = result.Id }, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAppointmentById(string id)
        {
            var result = await _appointmentService.GetAppointmentByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAppointment(string id, [FromBody] UpdateAppointmentRequest request)
        {
            var result = await _appointmentService.UpdateAppointmentAsync(id, request);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAppointment(string id)
        {
            var result = await _appointmentService.DeleteAppointmentAsync(id);
            if (!result) return NotFound();
            return Ok(new { message = "Appointment deleted successfully" });
        }

        [HttpGet]
        public async Task<IActionResult> GetAppointments([FromQuery] AppointmentSearchRequest request)
        {
            var result = await _appointmentService.GetAppointmentsAsync(request);
            return Ok(result);
        }
    }
}
