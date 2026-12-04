using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediCore.Application.Features.OPD.DTOs;
using MediCore.Application.Features.OPD.Interfaces;
using MediCore.Api.Controllers;

namespace MediCore.Api.Controllers
{
    [ApiController]
    [Route("api/appointments")]
    [Authorize]
    public class AppointmentController : BaseController
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentRequest request)
        {
            var appointmentId = await _appointmentService.CreateAppointmentAsync(request);
            return CreatedAtAction(nameof(GetAppointmentById), new { appointmentId = appointmentId }, new { appointmentId, message = "Appointment created successfully" });
        }

        [HttpGet("{appointmentId}")]
        public async Task<IActionResult> GetAppointmentById(string appointmentId)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(appointmentId);
            if (appointment == null)
                return NotFound();
            return Ok(appointment);
        }

        [HttpPut("{appointmentId}")]
        public async Task<IActionResult> UpdateAppointment(string appointmentId, [FromBody] UpdateAppointmentRequest request)
        {
            request.AppointmentId = appointmentId;
            var result = await _appointmentService.UpdateAppointmentAsync(request);
            return result ? Ok(new { message = "Appointment updated successfully" }) : NotFound();
        }

        [HttpDelete("{appointmentId}")]
        public async Task<IActionResult> CancelAppointment(string appointmentId, [FromBody] CancelAppointmentRequest request)
        {
            var result = await _appointmentService.CancelAppointmentAsync(appointmentId, request.Reason);
            return result ? Ok(new { message = "Appointment cancelled successfully" }) : NotFound();
        }

        [HttpPost("{appointmentId}/reschedule")]
        public async Task<IActionResult> RescheduleAppointment(string appointmentId, [FromBody] RescheduleAppointmentRequest request)
        {
            request.AppointmentId = appointmentId;
            var result = await _appointmentService.RescheduleAppointmentAsync(request);
            return result ? Ok(new { message = "Appointment rescheduled successfully" }) : NotFound();
        }

        [HttpGet]
        public async Task<IActionResult> GetAppointments([FromQuery] GetAppointmentListRequest request)
        {
            var response = await _appointmentService.GetAppointmentListAsync(request);
            return Ok(response);
        }

        [HttpGet("doctor/{doctorId}")]
        public async Task<IActionResult> GetAppointmentsByDoctor(string doctorId, [FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo, [FromQuery] string status)
        {
            var response = await _appointmentService.GetAppointmentsByDoctorAsync(doctorId, dateFrom, dateTo, status);
            return Ok(response);
        }

        [HttpGet("patient/{patientId}")]
        public async Task<IActionResult> GetAppointmentsByPatient(string patientId, [FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo, [FromQuery] string status)
        {
            var response = await _appointmentService.GetAppointmentsByPatientAsync(patientId, dateFrom, dateTo, status);
            return Ok(response);
        }

        [HttpGet("department/{departmentId}")]
        public async Task<IActionResult> GetAppointmentsByDepartment(string departmentId, [FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo, [FromQuery] string status)
        {
            var response = await _appointmentService.GetAppointmentsByDepartmentAsync(departmentId, dateFrom, dateTo, status);
            return Ok(response);
        }

        [HttpPost("{appointmentId}/token")]
        public async Task<IActionResult> GenerateToken([FromBody] GenerateTokenRequest request)
        {
            request.AppointmentId = appointmentId;
            var response = await _appointmentService.GenerateTokenAsync(request);
            return Ok(response);
        }

        [HttpPost("tokens/next")]
        public async Task<IActionResult> CallNextToken([FromBody] CallNextTokenRequest request)
        {
            var response = await _appointmentService.CallNextTokenAsync(request);
            return Ok(response);
        }

        [HttpPost("tokens/{tokenId}/complete")]
        public async Task<IActionResult> CompleteToken(string tokenId)
        {
            var result = await _appointmentService.CompleteTokenAsync(tokenId);
            return result ? Ok(new { message = "Token completed successfully" }) : NotFound();
        }

        [HttpPost("tokens/{tokenId}/cancel")]
        public async Task<IActionResult> CancelToken(string tokenId, [FromBody] CancelTokenRequest request)
        {
            var result = await _appointmentService.CancelTokenAsync(tokenId, request.Reason);
            return result ? Ok(new { message = "Token cancelled successfully" }) : NotFound();
        }

        [HttpGet("doctor/{doctorId}/schedule")]
        public async Task<IActionResult> GetDoctorSchedule(string doctorId, [FromQuery] DateTime date)
        {
            var schedule = await _appointmentService.GetDoctorScheduleAsync(doctorId, date);
            return Ok(schedule);
        }

        [HttpGet("doctor/{doctorId}/availability")]
        public async Task<IActionResult> GetDoctorAvailability(string doctorId, [FromQuery] DateTime dateFrom, [FromQuery] DateTime dateTo)
        {
            var availability = await _appointmentService.GetDoctorAvailabilityAsync(doctorId, dateFrom, dateTo);
            return Ok(availability);
        }

        [HttpPost("doctor/schedule")]
        public async Task<IActionResult> CreateDoctorSchedule([FromBody] CreateDoctorScheduleRequest request)
        {
            var result = await _appointmentService.CreateDoctorScheduleAsync(request);
            return result ? Ok(new { message = "Doctor schedule created successfully" }) : BadRequest();
        }

        [HttpPut("doctor/schedule/{scheduleId}")]
        public async Task<IActionResult> UpdateDoctorSchedule(string scheduleId, [FromBody] UpdateDoctorScheduleRequest request)
        {
            request.ScheduleId = scheduleId;
            var result = await _appointmentService.UpdateDoctorScheduleAsync(request);
            return result ? Ok(new { message = "Schedule updated successfully" }) : NotFound();
        }

        [HttpDelete("doctor/schedule/{scheduleId}")]
        public async Task<IActionResult> DeleteDoctorSchedule(string scheduleId)
        {
            var result = await _appointmentService.DeleteDoctorScheduleAsync(scheduleId);
            return result ? Ok(new { message = "Schedule deleted successfully" }) : NotFound();
        }

        [HttpPost("schedule/block")]
        public async Task<IActionResult> BlockTimeSlot([FromBody] BlockTimeSlotCommand request)
        {
            var result = await _appointmentService.BlockTimeSlotAsync(request);
            return result ? Ok(new { message = "Time slot blocked successfully" }) : NotFound();
        }

        [HttpPost("schedule/unblock")]
        public async Task<IActionResult> UnblockTimeSlot([FromBody] UnblockTimeSlotCommand request)
        {
            var result = await _appointmentService.UnblockTimeSlotAsync(request);
            return result ? Ok(new { message = "Time slot unblocked successfully" }) : NotFound();
        }

        [HttpGet("queue/doctor/{doctorId}")]
        public async Task<IActionResult> GetQueueTokens([FromQuery] DateTime tokenDate, [FromQuery] string status)
        {
            var response = await _appointmentService.GetQueueTokensAsync(doctorId, tokenDate, status);
            return Ok(response);
        }

        [HttpGet("queue/stats")]
        public async Task<IActionResult> GetQueueStatistics([FromQuery] string doctorId, [FromQuery] DateTime tokenDate)
        {
            var response = await _appointmentService.GetQueueStatisticsAsync(doctorId, tokenDate);
            return Ok(response);
        }

        [HttpGet("tokens/{tokenId}")]
        public async Task<IActionResult> GetTokenById(string tokenId)
        {
            var token = await _appointmentService.GetTokenByIdAsync(tokenId);
            if (token == null)
                return NotFound();
            return Ok(token);
        }
    }
}
