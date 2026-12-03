using MediatR;
using MediCore.Application.Features.IPD.DTOs;

namespace MediCore.Application.Features.IPD.Queries
{
    public class GetWardsByDepartmentQuery : IRequest<WardListResponse>
    {
        public string DepartmentId { get; set; } = string.Empty;
        public string WardType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
