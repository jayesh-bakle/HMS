using FluentValidation;
using MediCore.Application.Features.Inventory.Commands;

namespace MediCore.Application.Features.Inventory.Validators
{
    public class UpdateVendorCommandValidator : AbstractValidator<UpdateVendorCommand>
    {
        public UpdateVendorCommandValidator()
        {
            RuleFor(x => x.VendorId)
                .NotEmpty().WithMessage("Vendor ID is required");

            RuleFor(x => x.Name)
                .MaximumLength(200).When(x => !string.IsNullOrEmpty(x.Name))
                .WithMessage("Vendor name must not exceed 200 characters");

            RuleFor(x => x.ContactPerson)
                .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.ContactPerson))
                .WithMessage("Contact person must not exceed 100 characters");

            RuleFor(x => x.Email)
                .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
                .WithMessage("Invalid email format");

            RuleFor(x => x.Phone)
                .Matches(@"^[\+]?[0-9\s\-\(\)]{10,15}$").When(x => !string.IsNullOrEmpty(x.Phone))
                .WithMessage("Invalid phone number format");

            RuleFor(x => x.Address)
                .MaximumLength(500).WithMessage("Address must not exceed 500 characters");

            RuleFor(x => x.GSTNumber)
                .Matches(@"^\d{2}[A-Z]{5}\d{4}[A-Z]{1}[A-Z\d]{1}[Z]{1}$").When(x => !string.IsNullOrEmpty(x.GSTNumber))
                .WithMessage("Invalid GST number format");
        }
    }
}
