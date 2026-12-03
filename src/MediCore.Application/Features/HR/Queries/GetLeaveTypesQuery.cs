using MediatR;
using MediCore.Application.Features.HR.DTOs;

namespace MediCore.Application.Features.HR.Queries
{
    public class GetLeaveTypesQuery : IRequest<List<LeaveTypeResponse>>
    {
        public bool? IsActive { get; set; }
    }
}
