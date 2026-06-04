using Microsoft.EntityFrameworkCore;
using ShippingGateway.Infrastructure.Data.Entities;

namespace ShippingGateway.Infrastructure.Data.Repositories;

public class ShipmentRepository : IShipmentRepository
{
    private readonly ShippingGatewayDbContext _context;

    public ShipmentRepository(ShippingGatewayDbContext context)
    {
        _context = context;
    }

    public async Task<ShipmentEntity?> GetByIdAsync(int id)
    {
        return await _context.Shipments
            .Include(s => s.History)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<ShipmentEntity?> GetByTrackingNumberAsync(string trackingNumber)
    {
        return await _context.Shipments
            .Include(s => s.History)
            .FirstOrDefaultAsync(s => s.TrackingNumber == trackingNumber);
    }

    public async Task<IEnumerable<ShipmentEntity>> GetAllAsync()
    {
        return await _context.Shipments
            .Include(s => s.History)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<ShipmentEntity> AddAsync(ShipmentEntity shipment)
    {
        _context.Shipments.Add(shipment);
        await _context.SaveChangesAsync();
        return shipment;
    }

    public async Task<ShipmentEntity> UpdateAsync(ShipmentEntity shipment)
    {
        shipment.UpdatedAt = DateTime.UtcNow;
        _context.Shipments.Update(shipment);
        await _context.SaveChangesAsync();
        return shipment;
    }

    public async Task<ShipmentHistoryEntity> AddHistoryAsync(ShipmentHistoryEntity history)
    {
        _context.ShipmentHistory.Add(history);
        await _context.SaveChangesAsync();
        return history;
    }

    public async Task<IEnumerable<ShipmentHistoryEntity>> GetHistoryAsync(int shipmentId)
    {
        return await _context.ShipmentHistory
            .Where(h => h.ShipmentId == shipmentId)
            .OrderByDescending(h => h.Timestamp)
            .ToListAsync();
    }
}