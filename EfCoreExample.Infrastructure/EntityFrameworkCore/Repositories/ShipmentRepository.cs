using EfCoreExample.Domain.Shipments;
using Microsoft.EntityFrameworkCore;

namespace EfCoreExample.Infrastructure.EntityFrameworkCore.Repositories;

internal sealed class ShipmentRepository(ApplicationDbContext dbContext): IShipmentRepository
{
    public async Task AddAsync(Shipment shipment)
    {
        await dbContext.Shipments.AddAsync(shipment);
    }

    public async Task<Shipment?> GetByIdAsync(Guid shipmentId)
    {
        var shipment = await dbContext.Shipments
            .Where(x => x.Id == shipmentId)
            .FirstOrDefaultAsync();

        return shipment;
    }
}