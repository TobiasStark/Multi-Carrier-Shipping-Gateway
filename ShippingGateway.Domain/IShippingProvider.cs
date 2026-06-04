namespace ShippingGateway.Domain;

public interface IShippingProvider
{
    string ProviderName { get; }
    bool CanHandle(Shipment shipment);
    Task<ShippingResult> CreateShipmentAsync(Shipment shipment, CancellationToken token);
}