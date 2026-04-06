namespace EfCoreExample.Domain.Shipments;

public interface IShipmentRepository
{
    Task AddAsync(Shipment shipment);
    
    Task<Shipment?> GetByIdAsync(Guid shipmentId);
}