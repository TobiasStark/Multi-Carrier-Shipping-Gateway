using FluentValidation;
using ShippingGateway.Application.DTOs;

namespace ShippingGateway.Application.Validators;

public class CreateShipmentValidator : AbstractValidator<CreateShipmentRequest>
{
    public CreateShipmentValidator()
    {
        RuleFor(x => x.RecipientName)
            .NotEmpty().WithMessage("Recipient name is required")
            .MaximumLength(100).WithMessage("Recipient name cannot exceed 100 characters");

        RuleFor(x => x.Country)
            .NotEmpty().WithMessage("Country is required")
            .Length(2).WithMessage("Country must be a 2-letter ISO code")
            .Must(BeValidCountryCode).WithMessage("Country must be a valid ISO 2-letter code");

        RuleFor(x => x.WeightKg)
            .GreaterThan(0).WithMessage("Weight must be greater than 0")
            .LessThanOrEqualTo(50).WithMessage("Weight cannot exceed 50 kg");

        RuleFor(x => x.LengthCm)
            .GreaterThan(0).WithMessage("Length must be greater than 0")
            .LessThanOrEqualTo(200).WithMessage("Length cannot exceed 200 cm");

        RuleFor(x => x.WidthCm)
            .GreaterThan(0).WithMessage("Width must be greater than 0")
            .LessThanOrEqualTo(200).WithMessage("Width cannot exceed 200 cm");

        RuleFor(x => x.HeightCm)
            .GreaterThan(0).WithMessage("Height must be greater than 0")
            .LessThanOrEqualTo(200).WithMessage("Height cannot exceed 200 cm");
    }

    private bool BeValidCountryCode(string countryCode)
    {
        if (string.IsNullOrEmpty(countryCode) || countryCode.Length != 2)
            return false;

        return countryCode.All(char.IsUpper);
    }
}