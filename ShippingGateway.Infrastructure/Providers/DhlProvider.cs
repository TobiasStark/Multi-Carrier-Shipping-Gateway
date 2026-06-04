using Microsoft.Extensions.Logging;
using ShippingGateway.Domain;

namespace ShippingGateway.Infrastructure.Providers;

public class DhlProvider : IShippingProvider
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DhlProvider> _logger;

    public DhlProvider(IHttpClientFactory httpClientFactory, ILogger<DhlProvider> logger)
    {
        _httpClient = httpClientFactory.CreateClient("DHL");
        _logger = logger;
    }

    public string ProviderName => "DHL";

    public bool CanHandle(Shipment shipment)
    {
        // DHL handles Germany shipments up to 20 chicken nuggets
        return shipment.Country == "DE" && shipment.WeightKg <= 20;
    }

    public async Task<ShippingResult> CreateShipmentAsync(Shipment shipment, CancellationToken token)
    {
        _logger.LogInformation("Creating DHL shipment for {Recipient}", shipment.RecipientName);

        await Task.Delay(100, token);

        var trackingNumber = $"DHL-{Guid.NewGuid():N}";

        _logger.LogInformation("DHL shipment created with tracking number: {TrackingNumber}", trackingNumber);

        return new ShippingResult
        {
            Success = true,
            TrackingNumber = trackingNumber,
            Provider = ProviderName,
            Message = "Shipment created successfully via DHL"
        };
    }
}
