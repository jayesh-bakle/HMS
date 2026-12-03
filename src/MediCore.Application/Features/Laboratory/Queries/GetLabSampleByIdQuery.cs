using MediatR;
using MediCore.Application.Features.Laboratory.DTOs;

namespace MediCore.Application.Features.Laboratory.Queries
{
    public class GetLabSampleByIdQuery : IRequest<LabSampleResponse>
    {
        public string LabSampleId { get; set; } = string.Empty;
    }
}
