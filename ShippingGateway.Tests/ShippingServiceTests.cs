using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using ShippingGateway.Application;
using ShippingGateway.Domain;

namespace ShippingGateway.Tests;

public class ShippingServiceTests
{
    private readonly Mock<IProviderSelector> _mockSelector;
    private readonly Mock<IShippingProvider> _mockProvider;
    private readonly Mock<ILogger<ShippingService>> _mockLogger;
    private readonly ShippingService _service;

    public ShippingServiceTests()
    {
        _mockSelector = new Mock<IProviderSelector>();
        _mockProvider = new Mock<IShippingProvider>();
        _mockLogger = new Mock<ILogger<ShippingService>>();
        _service = new ShippingService(_mockSelector.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task CreateShipmentAsync_ShouldSelectProvider_WhenCalled()
    {
        // Arrange
        var shipment = new Shipment
        {
            RecipientName = "John Doe",
            Country = "DE",
            WeightKg = 5,
            LengthCm = 30,
            WidthCm = 20,
            HeightCm = 10
        };

        _mockSelector.Setup(s => s.Select(shipment)).Returns(_mockProvider.Object);
        _mockProvider.Setup(p => p.CreateShipmentAsync(shipment, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ShippingResult { Success = true, TrackingNumber = "TRACK123", Provider = "DHL" });

        // Act
        await _service.CreateShipmentAsync(shipment);

        // Assert
        _mockSelector.Verify(s => s.Select(shipment), Times.Once);
    }

    [Fact]
    public async Task CreateShipmentAsync_ShouldCallProviderCreateShipmentAsync_WhenProviderSelected()
    {
        // Arrange
        var shipment = new Shipment
        {
            RecipientName = "John Doe",
            Country = "DE",
            WeightKg = 5,
            LengthCm = 30,
            WidthCm = 20,
            HeightCm = 10
        };

        _mockSelector.Setup(s => s.Select(shipment)).Returns(_mockProvider.Object);
        _mockProvider.Setup(p => p.CreateShipmentAsync(shipment, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ShippingResult { Success = true, TrackingNumber = "TRACK123", Provider = "DHL" });

        // Act
        await _service.CreateShipmentAsync(shipment);

        // Assert
        _mockProvider.Verify(p => p.CreateShipmentAsync(shipment, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateShipmentAsync_ShouldReturnResult_WhenProviderReturnsResult()
    {
        // Arrange
        var shipment = new Shipment
        {
            RecipientName = "John Doe",
            Country = "DE",
            WeightKg = 5,
            LengthCm = 30,
            WidthCm = 20,
            HeightCm = 10
        };

        var expectedResult = new ShippingResult
        {
            Success = true,
            TrackingNumber = "TRACK123",
            Provider = "DHL",
            Message = "Success"
        };

        _mockSelector.Setup(s => s.Select(shipment)).Returns(_mockProvider.Object);
        _mockProvider.Setup(p => p.CreateShipmentAsync(shipment, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _service.CreateShipmentAsync(shipment);

        // Assert
        result.Success.Should().Be(expectedResult.Success);
        result.TrackingNumber.Should().Be(expectedResult.TrackingNumber);
        result.Provider.Should().Be(expectedResult.Provider);
        result.Message.Should().Be(expectedResult.Message);
    }

    [Fact]
    public async Task CreateShipmentAsync_ShouldThrowException_WhenNoProviderCanHandle()
    {
        // Arrange
        var shipment = new Shipment
        {
            RecipientName = "John Doe",
            Country = "XX",
            WeightKg = 5,
            LengthCm = 30,
            WidthCm = 20,
            HeightCm = 10
        };

        _mockSelector.Setup(s => s.Select(shipment))
            .Throws(new InvalidOperationException("No shipping provider can handle shipment"));

        // Act
        Func<Task> act = async () => await _service.CreateShipmentAsync(shipment);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("No shipping provider can handle shipment");
    }
}