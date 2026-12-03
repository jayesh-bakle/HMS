using FluentValidation;
using MediCore.Application.Features.IPD.Commands;

namespace MediCore.Application.Features.IPD.Validators
{
    public class UpdateWardCommandValidator : AbstractValidator<UpdateWardCommand>
    {
        public UpdateWardCommandValidator()
        {
            RuleFor(x => x.WardId)
                .NotEmpty().WithMessage("Ward ID is required");

            RuleFor(x => x.Name)
                .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.Name))
                .WithMessage("Ward name must not exceed 100 characters");

            RuleFor(x => x.WardType)
                .MaximumLength(50).When(x => !string.IsNullOrEmpty(x.WardType))
                .WithMessage("Ward type must not exceed 50 characters");

            RuleFor(x => x.TotalBeds)
                .GreaterThan(0).When(x => x.TotalBeds.HasValue)
                .WithMessage("Total beds must be greater than 0");

            RuleFor(x => x.OccupiedBeds)
                .GreaterThanOrEqualTo(0).When(x => x.OccupiedBeds.HasValue)
                .WithMessage("Occupied beds cannot be negative");

            RuleFor(x => x.AvailableBeds)
                .GreaterThanOrEqualTo(0).When(x => x.AvailableBeds.HasValue)
                .WithMessage("Available beds cannot be negative");

            RuleFor(x => x.ReservedBeds)
                .GreaterThanOrEqualTo(0).When(x => x.ReservedBeds.HasValue)
                .WithMessage("Reserved beds cannot be negative");

            RuleFor(x => x.MaintenanceBeds)
                .GreaterThanOrEqualTo(0).When(x => x.MaintenanceBeds.HasValue)
                .WithMessage("Maintenance beds cannot be negative");

            RuleFor(x => x)
                .Must(x => !x.TotalBeds.HasValue || 
                    (!x.OccupiedBeds.HasValue || x.OccupiedBeds.Value <= x.TotalBeds.Value) &&
                    (!x.AvailableBeds.HasValue || x.AvailableBeds.Value <= x.TotalBeds.Value) &&
                    (!x.ReservedBeds.HasValue || x.ReservedBeds.Value <= x.TotalBeds.Value) &&
                    (!x.MaintenanceBeds.HasValue || x.MaintenanceBeds.Value <= x.TotalBeds.Value))
                .WithMessage("Bed counts cannot exceed total beds");
        }
    }
}
