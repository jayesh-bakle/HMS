using MediatR;
using MediCore.Application.Features.Clinical.Commands;
using MediCore.Application.Features.Clinical.DTOs;
using MediCore.Application.Features.Clinical.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Handlers
{
    public class CreateClinicalAmendmentCommandHandler : IRequestHandler<CreateClinicalAmendmentCommand, string>
    {
        private readonly IClinicalService _clinicalService;

        public CreateClinicalAmendmentCommandHandler(IClinicalService clinicalService)
        {
            _clinicalService = clinicalService;
        }

        public async Task<string> Handle(CreateClinicalAmendmentCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new CreateClinicalAmendmentRequest
            {
                OriginalClinicalNoteId = request.OriginalClinicalNoteId,
                AmendedBy = request.AmendedBy,
                OriginalContent = request.OriginalContent,
                AmendedContent = request.AmendedContent,
                Reason = request.Reason
            };

            return await _clinicalService.CreateClinicalAmendmentAsync(requestDto);
        }
    }
}
