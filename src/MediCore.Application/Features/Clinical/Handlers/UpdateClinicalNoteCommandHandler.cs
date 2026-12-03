using MediatR;
using MediCore.Application.Features.Clinical.Commands;
using MediCore.Application.Features.Clinical.DTOs;
using MediCore.Application.Features.Clinical.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MediCore.Application.Features.Clinical.Handlers
{
    public class UpdateClinicalNoteCommandHandler : IRequestHandler<UpdateClinicalNoteCommand, bool>
    {
        private readonly IClinicalService _clinicalService;

        public UpdateClinicalNoteCommandHandler(IClinicalService clinicalService)
        {
            _clinicalService = clinicalService;
        }

        public async Task<bool> Handle(UpdateClinicalNoteCommand request, CancellationToken cancellationToken)
        {
            var requestDto = new UpdateClinicalNoteRequest
            {
                ClinicalNoteId = request.ClinicalNoteId,
                Title = request.Title,
                Content = request.Content,
                Tags = request.Tags
            };

            return await _clinicalService.UpdateClinicalNoteAsync(requestDto);
        }
    }
}
