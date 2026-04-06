using EfCoreExample.Domain.Abstractions;
using EfCoreExample.Domain.Shipments;

namespace EfCoreExample.Application.Shipments.Complete;

internal sealed class CompleteShipmentApplicationService(IShipmentRepository shipmentRepository, IUnitOfWork unitOfWork): ICompleteShipmentApplicationService
{
    public async Task CompleteAsync(Guid shipmentId)
    {
        var shipment = await shipmentRepository.GetByIdAsync(shipmentId);
        if (shipment == null)
        {
            throw new ArgumentException($"Shipment with id {shipmentId} not found");
        }
        
        shipment.Complete();

        await unitOfWork.SaveChangesAsync();
    }
}