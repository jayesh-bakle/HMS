using MediatR;
using MediCore.Application.Features.Laboratory.DTOs;

namespace MediCore.Application.Features.Laboratory.Queries
{
    public class GetLabTestByIdQuery : IRequest<LabTestResponse>
    {
        public string LabTestId { get; set; } = string.Empty;
    }
}
