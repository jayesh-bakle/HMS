using FluentValidation;
using MediCore.Application.Features.OPD.Commands;

namespace MediCore.Application.Features.OPD.Validators
{
    public class DeleteDoctorScheduleCommandValidator : AbstractValidator<DeleteDoctorScheduleCommand>
    {
        public DeleteDoctorScheduleCommandValidator()
        {
            RuleFor(x => x.ScheduleId)
                .NotEmpty().WithMessage("Schedule ID is required");
        }
    }
}
