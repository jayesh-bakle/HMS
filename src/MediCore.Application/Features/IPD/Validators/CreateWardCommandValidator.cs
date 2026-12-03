using FluentValidation;
using MediCore.Application.Features.IPD.Commands;

namespace MediCore.Application.Features.IPD.Validators
{
    public class CreateWardCommandValidator : AbstractValidator<CreateWardCommand>
    {
        public CreateWardCommandValidator()
        {
            RuleFor(x => x.DepartmentId)
                .NotEmpty().WithMessage("Department ID is required");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ward name is required")
                .MaximumLength(100).WithMessage("Ward name must not exceed 100 characters");

            RuleFor(x => x.WardType)
                .NotEmpty().WithMessage("Ward type is required")
                .MaximumLength(50).WithMessage("Ward type must not exceed 50 characters");

            RuleFor(x => x.TotalBeds)
                .GreaterThan(0).WithMessage("Total beds must be greater than 0");

            RuleFor(x => x.OccupiedBeds)
                .GreaterThanOrEqualTo(0).WithMessage("Occupied beds cannot be negative");

            RuleFor(x => x.AvailableBeds)
                .GreaterThanOrEqualTo(0).WithMessage("Available beds cannot be negative");

            RuleFor(x => x.ReservedBeds)
                .GreaterThanOrEqualTo(0).WithMessage("Reserved beds cannot be negative");

            RuleFor(x => x.MaintenanceBeds)
                .GreaterThanOrEqualTo(0).WithMessage("Maintenance beds cannot be negative");

            RuleFor(x => x)
                .Must(x => x.OccupiedBeds + x.AvailableBeds + x.ReservedBeds + x.MaintenanceBeds == x.TotalBeds)
                .WithMessage("Sum of bed categories must equal total beds");
        }
    }
}
