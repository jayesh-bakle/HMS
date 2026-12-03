using MediatR;
using MediCore.Application.Features.Laboratory.Commands;
using MediCore.Application.Features.Laboratory.DTOs;
using MediCore.Application.Features.Laboratory.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Laboratory.Handlers
{
    public class CreateLabOrderCommandHandler : IRequestHandler<CreateLabOrderCommand, string>
    {
        private readonly ILabOrderService _labOrderService;

        public CreateLabOrderCommandHandler(ILabOrderService labOrderService)
        {
            _labOrderService = labOrderService;
        }

        public async Task<string> Handle(CreateLabOrderCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreateLabOrderRequest
            {
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                AppointmentId = request.AppointmentId,
                OrderDate = request.OrderDate,
                Status = request.Status,
                Priority = request.Priority,
                Notes = request.Notes,
                Items = request.Items
            };

            return await _labOrderService.CreateLabOrderAsync(requestDto);
        }
    }
}
