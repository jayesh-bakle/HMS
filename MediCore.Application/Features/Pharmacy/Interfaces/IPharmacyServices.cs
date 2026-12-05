using MediCore.Application.Features.Pharmacy.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Pharmacy.Interfaces
{
    public interface IPrescriptionService
    {
        Task<PrescriptionResponse> CreatePrescriptionAsync(CreatePrescriptionRequest request);
        Task<PrescriptionResponse?> GetPrescriptionByIdAsync(string id);
        Task<PrescriptionResponse?> UpdatePrescriptionAsync(string id, UpdatePrescriptionRequest request);
        Task<bool> DeletePrescriptionAsync(string id);
        Task<PrescriptionListResponse> GetPrescriptionsAsync(string? status = null, int pageNumber = 1, int pageSize = 20);
    }
    public interface IMedicineService
    {
        Task<MedicineResponse> CreateMedicineAsync(CreateMedicineRequest request);
        Task<MedicineResponse?> GetMedicineByIdAsync(string id);
        Task<MedicineResponse?> UpdateMedicineAsync(string id, CreateMedicineRequest request);
        Task<bool> DeleteMedicineAsync(string id);
        Task<MedicineListResponse> GetMedicinesAsync(string? category = null, int pageNumber = 1, int pageSize = 20);
    }
}
