using FluentAssertions;
using Moq;
using ShippingGateway.Application;
using ShippingGateway.Domain;

namespace ShippingGateway.Tests;

public class ProviderSelectorTests
{
    private readonly Mock<IShippingProvider> _mockDhlProvider;
    private readonly Mock<IShippingProvider> _mockUpsProvider;
    private readonly ProviderSelector _selector;

    public ProviderSelectorTests()
    {
        _mockDhlProvider = new Mock<IShippingProvider>();
        _mockUpsProvider = new Mock<IShippingProvider>();
        
        _mockDhlProvider.Setup(p => p.ProviderName).Returns("DHL");
        _mockUpsProvider.Setup(p => p.ProviderName).Returns("UPS");

        var providers = new List<IShippingProvider> { _mockDhlProvider.Object, _mockUpsProvider.Object };
        _selector = new ProviderSelector(providers);
    }

    [Fact]
    public void Select_ShouldReturnFirstMatchingProvider_WhenMultipleProvidersCanHandle()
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

        _mockDhlProvider.Setup(p => p.CanHandle(shipment)).Returns(true);
        _mockUpsProvider.Setup(p => p.CanHandle(shipment)).Returns(true);

        // Act
        var result = _selector.Select(shipment);

        // Assert
        Assert.Same(_mockDhlProvider.Object, result);
    }

    [Fact]
    public void Select_ShouldReturnMatchingProvider_WhenOnlyOneCanHandle()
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

        _mockDhlProvider.Setup(p => p.CanHandle(shipment)).Returns(true);
        _mockUpsProvider.Setup(p => p.CanHandle(shipment)).Returns(false);

        // Act
        var result = _selector.Select(shipment);

        // Assert
        Assert.Same(_mockDhlProvider.Object, result);
    }

    [Fact]
    public void Select_ShouldThrowException_WhenNoProviderCanHandle()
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

        _mockDhlProvider.Setup(p => p.CanHandle(shipment)).Returns(false);
        _mockUpsProvider.Setup(p => p.CanHandle(shipment)).Returns(false);

        // Act
        Func<IShippingProvider> act = () => _selector.Select(shipment);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("No shipping provider can handle shipment for country: XX");
    }
}