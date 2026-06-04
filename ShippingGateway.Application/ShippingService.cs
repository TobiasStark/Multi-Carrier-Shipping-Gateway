using Microsoft.Extensions.Logging;
using ShippingGateway.Domain;
using ShippingGateway.Infrastructure.Data.Repositories;

namespace ShippingGateway.Application;

public class ShippingService : IShippingService
{
    private readonly IProviderSelector _selector;
    private readonly ILogger<ShippingService> _logger;
    private readonly IShipmentRepository? _repository;

    public ShippingService(IProviderSelector selector, ILogger<ShippingService> logger, IShipmentRepository? repository = null)
    {
        _selector = selector;
        _logger = logger;
        _repository = repository;
    }

    public async Task<ShippingResult> CreateShipmentAsync(Shipment shipment, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating shipment for recipient: {RecipientName}, country: {Country}", 
            shipment.RecipientName, shipment.Country);

        var provider = _selector.Select(shipment);
        
        _logger.LogInformation("Provider selected: {Provider}", provider.ProviderName);

        var result = await provider.CreateShipmentAsync(shipment, cancellationToken);

        if (result.Success)
        {
            _logger.LogInformation("Shipment created successfully. Tracking number: {TrackingNumber}, Provider: {Provider}", 
                result.TrackingNumber, result.Provider);

            if (_repository != null)
            {
                try
                {
                    var entity = new Infrastructure.Data.Entities.ShipmentEntity
                    {
                        RecipientName = shipment.RecipientName,
                        Country = shipment.Country,
                        WeightKg = shipment.WeightKg,
                        LengthCm = shipment.LengthCm,
                        WidthCm = shipment.WidthCm,
                        HeightCm = shipment.HeightCm,
                        Provider = result.Provider,
                        TrackingNumber = result.TrackingNumber,
                        Status = "Created",
                        CreatedAt = DateTime.UtcNow
                    };

                    await _repository.AddAsync(entity);
                    
                    await _repository.AddHistoryAsync(new Infrastructure.Data.Entities.ShipmentHistoryEntity
                    {
                        ShipmentId = entity.Id,
                        Status = "Created",
                        Message = result.Message,
                        Timestamp = DateTime.UtcNow
                    });

                    _logger.LogInformation("Shipment saved to database with ID: {ShipmentId}", entity.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to save shipment to database");
                    throw;
                }
            }
        }
        else
        {
            _logger.LogError("Shipment creation failed. Message: {Message}", result.Message);
        }

        return result;
    }
}