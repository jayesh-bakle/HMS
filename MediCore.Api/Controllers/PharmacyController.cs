using Microsoft.AspNetCore.Mvc;
using MediCore.Application.Features.Pharmacy.DTOs;
using MediCore.Application.Features.Pharmacy.Interfaces;

namespace MediCore.Api.Controllers
{
    [ApiController]
    [Route("api/pharmacy/prescriptions")]
    public class PrescriptionController : ControllerBase
    {
        private readonly IPrescriptionService _prescriptionService;
        public PrescriptionController(IPrescriptionService prescriptionService) { _prescriptionService = prescriptionService; }

        [HttpPost]
        public async Task<IActionResult> CreatePrescription([FromBody] CreatePrescriptionRequest request)
        {
            var result = await _prescriptionService.CreatePrescriptionAsync(request);
            return CreatedAtAction(nameof(GetPrescriptionById), new { id = result.Id }, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPrescriptionById(string id)
        {
            var result = await _prescriptionService.GetPrescriptionByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePrescription(string id, [FromBody] UpdatePrescriptionRequest request)
        {
            var result = await _prescriptionService.UpdatePrescriptionAsync(id, request);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePrescription(string id)
        {
            var result = await _prescriptionService.DeletePrescriptionAsync(id);
            if (!result) return NotFound();
            return Ok(new { message = "Prescription deleted successfully" });
        }

        [HttpGet]
        public async Task<IActionResult> GetPrescriptions([FromQuery] string? status = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _prescriptionService.GetPrescriptionsAsync(status, pageNumber, pageSize);
            return Ok(result);
        }
    }

    [ApiController]
    [Route("api/pharmacy/medicines")]
    public class MedicineController : ControllerBase
    {
        private readonly IMedicineService _medicineService;
        public MedicineController(IMedicineService medicineService) { _medicineService = medicineService; }

        [HttpPost]
        public async Task<IActionResult> CreateMedicine([FromBody] CreateMedicineRequest request)
        {
            var result = await _medicineService.CreateMedicineAsync(request);
            return CreatedAtAction(nameof(GetMedicineById), new { id = result.Id }, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMedicineById(string id)
        {
            var result = await _medicineService.GetMedicineByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMedicine(string id, [FromBody] CreateMedicineRequest request)
        {
            var result = await _medicineService.UpdateMedicineAsync(id, request);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMedicine(string id)
        {
            var result = await _medicineService.DeleteMedicineAsync(id);
            if (!result) return NotFound();
            return Ok(new { message = "Medicine deleted successfully" });
        }

        [HttpGet]
        public async Task<IActionResult> GetMedicines([FromQuery] string? category = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _medicineService.GetMedicinesAsync(category, pageNumber, pageSize);
            return Ok(result);
        }
    }
}
