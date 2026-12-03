using FluentValidation;
using MediCore.Application.Features.IPD.Commands;

namespace MediCore.Application.Features.IPD.Validators
{
    public class CreateAdmissionCommandValidator : AbstractValidator<CreateAdmissionCommand>
    {
        public CreateAdmissionCommandValidator()
        {
            RuleFor(x => x.PatientId)
                .NotEmpty().WithMessage("Patient ID is required");

            RuleFor(x => x.WardId)
                .NotEmpty().WithMessage("Ward ID is required");

            RuleFor(x => x.DoctorId)
                .NotEmpty().WithMessage("Doctor ID is required");

            RuleFor(x => x.AdmissionDate)
                .NotEmpty().WithMessage("Admission date is required")
                .LessThanOrEqualTo(DateTime.Today).WithMessage("Admission date cannot be in the future");

            RuleFor(x => x.AdmissionType)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Emergency", "Planned", "Transfer" }.Contains(x))
                .WithMessage("Invalid admission type");

            RuleFor(x => x.Status)
                .Must(x => string.IsNullOrEmpty(x) || new[] { "Admitted", "Discharged", "Transferred" }.Contains(x))
                .WithMessage("Invalid admission status");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters");

            RuleForEach(x => x.Items).SetValidator(new CreateAdmissionItemRequestValidator());
        }
    }

    public class CreateAdmissionItemRequestValidator : AbstractValidator<CreateAdmissionItemRequest>
    {
        public CreateAdmissionItemRequestValidator()
        {
            RuleFor(x => x.ItemType)
                .NotEmpty().WithMessage("Item type is required")
                .MaximumLength(50).WithMessage("Item type must not exceed 50 characters");

            RuleFor(x => x.ItemId)
                .NotEmpty().WithMessage("Item ID is required");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than 0");

            RuleFor(x => x.UnitPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Unit price must be greater than or equal to 0");

            RuleFor(x => x.DiscountAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Discount amount must be greater than or equal to 0");

            RuleFor(x => x.TaxAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Tax amount must be greater than or equal to 0");

            RuleFor(x => x.TotalAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Total amount must be greater than or equal to 0");
        }
    }
}
