using ShippingGateway.Domain;

namespace ShippingGateway.Application;

public interface IShippingService
{
    Task<ShippingResult> CreateShipmentAsync(Shipment shipment, CancellationToken cancellationToken = default);
}