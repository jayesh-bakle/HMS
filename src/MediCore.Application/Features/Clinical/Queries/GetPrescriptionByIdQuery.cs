using MediatR;
using MediCore.Application.Features.Clinical.DTOs;

namespace MediCore.Application.Features.Clinical.Queries
{
    public class GetPrescriptionByIdQuery : IRequest<PrescriptionResponse>
    {
        public string PrescriptionId { get; set; } = string.Empty;
    }
}
