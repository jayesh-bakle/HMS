using MediatR;
using MediCore.Application.Features.Clinical.DTOs;

namespace MediCore.Application.Features.Clinical.Commands
{
    public class UpdatePrescriptionCommand : IRequest<bool>
    {
        public string PrescriptionId { get; set; } = string.Empty;
        public DateTime? PrescriptionDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public List<PrescriptionItemRequest> Items { get; set; } = new();
    }
}
