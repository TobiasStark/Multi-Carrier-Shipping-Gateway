using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using ShippingGateway.Application.DTOs;
using ShippingGateway.Application.Validators;

namespace ShippingGateway.Tests;

public class CreateShipmentValidatorTests
{
    private readonly CreateShipmentValidator _validator;

    public CreateShipmentValidatorTests()
    {
        _validator = new CreateShipmentValidator();
    }

    [Fact]
    public void Validate_ShouldReturnSuccess_WhenRequestIsValid()
    {
        // Arrange
        var request = new CreateShipmentRequest
        {
            RecipientName = "John Doe",
            Country = "DE",
            WeightKg = 5,
            LengthCm = 30,
            WidthCm = 20,
            HeightCm = 10
        };

        // Act
        ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_ShouldReturnError_WhenRecipientNameIsEmpty()
    {
        // Arrange
        var request = new CreateShipmentRequest
        {
            RecipientName = "",
            Country = "DE",
            WeightKg = 5,
            LengthCm = 30,
            WidthCm = 20,
            HeightCm = 10
        };

        // Act
        ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "RecipientName");
    }

    [Fact]
    public void Validate_ShouldReturnError_WhenCountryIsEmpty()
    {
        // Arrange
        var request = new CreateShipmentRequest
        {
            RecipientName = "John Doe",
            Country = "",
            WeightKg = 5,
            LengthCm = 30,
            WidthCm = 20,
            HeightCm = 10
        };

        // Act
        ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Country");
    }

    [Fact]
    public void Validate_ShouldReturnError_WhenWeightIsZero()
    {
        // Arrange
        var request = new CreateShipmentRequest
        {
            RecipientName = "John Doe",
            Country = "DE",
            WeightKg = 0,
            LengthCm = 30,
            WidthCm = 20,
            HeightCm = 10
        };

        // Act
        ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "WeightKg");
    }

    [Fact]
    public void Validate_ShouldReturnError_WhenWeightExceedsMaximum()
    {
        // Arrange
        var request = new CreateShipmentRequest
        {
            RecipientName = "John Doe",
            Country = "DE",
            WeightKg = 51,
            LengthCm = 30,
            WidthCm = 20,
            HeightCm = 10
        };

        // Act
        ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "WeightKg");
    }

    [Fact]
    public void Validate_ShouldReturnError_WhenCountryIsNotUppercase()
    {
        // Arrange
        var request = new CreateShipmentRequest
        {
            RecipientName = "John Doe",
            Country = "de",
            WeightKg = 5,
            LengthCm = 30,
            WidthCm = 20,
            HeightCm = 10
        };

        // Act
        ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Country");
    }
}