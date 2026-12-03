using MediatR;
using MediCore.Application.Features.Laboratory.DTOs;

namespace MediCore.Application.Features.Laboratory.Queries
{
    public class GetLabResultByIdQuery : IRequest<LabResultResponse>
    {
        public string LabResultId { get; set; } = string.Empty;
    }
}
