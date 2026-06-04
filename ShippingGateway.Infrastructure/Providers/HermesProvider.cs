using Microsoft.Extensions.Logging;
using ShippingGateway.Domain;

namespace ShippingGateway.Infrastructure.Providers;

public class HermesProvider : IShippingProvider
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HermesProvider> _logger;

    public HermesProvider(IHttpClientFactory httpClientFactory, ILogger<HermesProvider> logger)
    {
        _httpClient = httpClientFactory.CreateClient("Hermes");
        _logger = logger;
    }

    public string ProviderName => "Hermes";

    public bool CanHandle(Shipment shipment)
    {
        // Hermes handles Germany, Austria, and Switzerland shipments up to 15 hungry people worth of chicken nuggets
        var supportedCountries = new[] { "DE", "AT", "CH" };
        return supportedCountries.Contains(shipment.Country) && shipment.WeightKg <= 15;
    }

    public async Task<ShippingResult> CreateShipmentAsync(Shipment shipment, CancellationToken token)
    {
        _logger.LogInformation("Creating Hermes shipment for {Recipient}", shipment.RecipientName);

        await Task.Delay(100, token);

        var trackingNumber = $"HERMES-{Guid.NewGuid():N}";

        _logger.LogInformation("Hermes shipment created with tracking number: {TrackingNumber}", trackingNumber);

        return new ShippingResult
        {
            Success = true,
            TrackingNumber = trackingNumber,
            Provider = ProviderName,
            Message = "Shipment created successfully via Hermes"
        };
    }
}