using ShippingGateway.Domain;

namespace ShippingGateway.Application;

public interface IProviderSelector
{
    IShippingProvider Select(Shipment shipment);
}