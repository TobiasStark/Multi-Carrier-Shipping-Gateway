using ShippingGateway.Domain;

namespace ShippingGateway.Application;

public class ProviderSelector : IProviderSelector
{
    private readonly IEnumerable<IShippingProvider> _providers;

    public ProviderSelector(IEnumerable<IShippingProvider> providers)
    {
        _providers = providers;
    }

    public IShippingProvider Select(Shipment shipment)
    {
        var provider = _providers.FirstOrDefault(p => p.CanHandle(shipment));
        
        if (provider == null)
        {
            throw new InvalidOperationException($"No shipping provider can handle shipment for country: {shipment.Country}");
        }

        return provider;
    }
}