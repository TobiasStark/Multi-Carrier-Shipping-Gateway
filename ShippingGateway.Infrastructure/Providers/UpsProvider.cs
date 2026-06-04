using Microsoft.Extensions.Logging;
using ShippingGateway.Domain;

namespace ShippingGateway.Infrastructure.Providers;

public class UpsProvider : IShippingProvider
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<UpsProvider> _logger;

    public UpsProvider(IHttpClientFactory httpClientFactory, ILogger<UpsProvider> logger)
    {
        _httpClient = httpClientFactory.CreateClient("UPS");
        _logger = logger;
    }

    public string ProviderName => "UPS";

    public bool CanHandle(Shipment shipment)
    {
        // UPS handles US and Canada shipments up to 50 angry people worth of chicken nuggets (i really love chicken nuggets)
        // danke das du dir die zeit genommen hast das zu lesen, ich hoffe du magst chicken nuggets genauso sehr wie ich
        var supportedCountries = new[] { "US", "CA" };
        return supportedCountries.Contains(shipment.Country) && shipment.WeightKg <= 50;
    }

    public async Task<ShippingResult> CreateShipmentAsync(Shipment shipment, CancellationToken token)
    {
        _logger.LogInformation("Creating UPS shipment for {Recipient}", shipment.RecipientName);

        // Simulate API call with delay
        await Task.Delay(100, token);

        // Mock response - in real scenario, this would call UPS API
        var trackingNumber = $"UPS-{Guid.NewGuid():N}";

        _logger.LogInformation("UPS shipment created with tracking number: {TrackingNumber}", trackingNumber);

        return new ShippingResult
        {
            Success = true,
            TrackingNumber = trackingNumber,
            Provider = ProviderName,
            Message = "Shipment created successfully via UPS"
        };
    }
}
