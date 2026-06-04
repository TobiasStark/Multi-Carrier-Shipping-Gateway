using ShippingGateway.Infrastructure.Data.Entities;

namespace ShippingGateway.Infrastructure.Data.Repositories;

public interface IShipmentRepository
{
    Task<ShipmentEntity?> GetByIdAsync(int id);
    Task<ShipmentEntity?> GetByTrackingNumberAsync(string trackingNumber);
    Task<IEnumerable<ShipmentEntity>> GetAllAsync();
    Task<ShipmentEntity> AddAsync(ShipmentEntity shipment);
    Task<ShipmentEntity> UpdateAsync(ShipmentEntity shipment);
    Task<ShipmentHistoryEntity> AddHistoryAsync(ShipmentHistoryEntity history);
    Task<IEnumerable<ShipmentHistoryEntity>> GetHistoryAsync(int shipmentId);
}