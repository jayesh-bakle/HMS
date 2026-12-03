using MediatR;
using MediCore.Application.Features.IPD.DTOs;

namespace MediCore.Application.Features.IPD.Commands
{
    public class DischargePatientCommand : IRequest<bool>
    {
        public string AdmissionId { get; set; } = string.Empty;
        public DateTime DischargeDate { get; set; } = DateTime.UtcNow;
        public string DischargeType { get; set; } = string.Empty; // Normal, Transfer, Death, LAMA, Referral
        public string DischargeSummary { get; set; } = string.Empty;
        public string DischargeInstructions { get; set; } = string.Empty;
        public string DischargeCondition { get; set; } = string.Empty; // Stable, Improved, Critical, Death
    }
}
