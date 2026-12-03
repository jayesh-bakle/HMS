using MediatR;
using MediCore.Application.Features.IPD.DTOs;

namespace MediCore.Application.Features.IPD.Queries
{
    public class GetAdmissionByIdQuery : IRequest<AdmissionResponse>
    {
        public string AdmissionId { get; set; } = string.Empty;
    }
}
