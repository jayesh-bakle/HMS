using MediatR;
using MediCore.Application.Features.Billing.Commands;
using MediCore.Application.Features.Billing.DTOs;
using MediCore.Application.Features.Billing.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Billing.Handlers
{
    public class UpdatePaymentCommandHandler : IRequestHandler<UpdatePaymentCommand, bool>
    {
        private readonly IPaymentService _paymentService;

        public UpdatePaymentCommandHandler(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        public async Task<bool> Handle(UpdatePaymentCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new UpdatePaymentRequest
            {
                PaymentId = request.PaymentId,
                Amount = request.Amount,
                PaymentMode = request.PaymentMode,
                ReferenceNumber = request.ReferenceNumber,
                Notes = request.Notes
            };

            return await _paymentService.UpdatePaymentAsync(requestDto);
        }
    }
}
